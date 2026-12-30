using System.Linq.Dynamic.Core;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class UsersRepository : GenericRepository<User>, IUsersRepository
{
    public UsersRepository(ApplicationDbContext context)
        : base(context)
    { }

    public Task<User?> GetByHandleAsync(string handle) => FindByHandleAsync(handle, default);

    public async Task<Dictionary<string, string>> GetCodeforcesAliasesAsync()
    {
        var aliases = await (from alias in _context.UserHandleAliases.AsNoTracking()
                             join user in _dbSet.AsNoTracking() on alias.UserId equals user.Id
                             select new { alias.Handle, Canonical = user.Handle }).ToListAsync();
        return aliases.ToDictionary(a => a.Handle, a => a.Canonical, StringComparer.OrdinalIgnoreCase);
    }

    // Only call with handles resolved by Codeforces user.info (historic handles enabled).
    // Never infer identity from names, rating, school or a registration timestamp alone.
    public async Task<User?> ReconcileCodeforcesHandlesAsync(string canonicalHandle,
        long registrationTimeSeconds, IReadOnlyCollection<string> confirmedHandles)
    {
        if (string.IsNullOrWhiteSpace(canonicalHandle) || registrationTimeSeconds <= 0)
            throw new InvalidOperationException("Codeforces did not return a valid account identity.");

        canonicalHandle = canonicalHandle.Trim();
        var canonicalKey = canonicalHandle.ToLowerInvariant();
        var keys = confirmedHandles.Append(canonicalHandle)
            .Where(h => !string.IsNullOrWhiteSpace(h))
            .Select(h => h.Trim().ToLowerInvariant()).Distinct().ToArray();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        // Serialize identity changes and normal account insertion across loader instances.
        await _context.Database.ExecuteSqlRawAsync(
            "LOCK TABLE users, user_handle_aliases IN SHARE ROW EXCLUSIVE MODE");

        var matchingAliases = await _context.UserHandleAliases.AsNoTracking()
            .Where(a => keys.Contains(a.Handle)).ToListAsync();
        var aliasIds = matchingAliases.Select(a => a.UserId).Distinct().ToArray();
        var candidates = await _dbSet.AsNoTracking()
            .Where(u => keys.Contains(u.Handle.ToLower()) || aliasIds.Contains(u.Id)).ToListAsync();

        if (candidates.Count == 0)
        {
            await transaction.CommitAsync();
            return null;
        }

        if (candidates.Any(u => u.RegistrationTimeSeconds > 0 &&
                               u.RegistrationTimeSeconds != registrationTimeSeconds) ||
            candidates.Select(u => u.DlId).OfType<long>().Distinct().Count() > 1)
        {
            throw new InvalidOperationException(
                $"Conflicting existing identity for Codeforces handle {canonicalHandle}; no records merged.");
        }

        // Retain an already linked DL identity, then a previously established alias target,
        // then an old handle's ID rather than the newly inserted canonical duplicate.
        var winner = candidates
            .OrderByDescending(u => u.DlId.HasValue)
            .ThenByDescending(u => aliasIds.Contains(u.Id))
            .ThenByDescending(u => !string.Equals(u.Handle, canonicalHandle, StringComparison.OrdinalIgnoreCase))
            .ThenBy(u => u.Id)
            .First();
        var loserIds = candidates.Where(u => u.Id != winner.Id).Select(u => u.Id).ToArray();

        var historicKeys = keys.Concat(candidates.Select(u => u.Handle.ToLowerInvariant()))
            .Where(h => h != canonicalKey).Distinct().ToArray();
        var existingKeys = matchingAliases.Select(a => a.Handle).ToHashSet(StringComparer.Ordinal);
        var hasChanges = winner.Handle != canonicalHandle || loserIds.Length > 0 ||
                         historicKeys.Any(h => !existingKeys.Contains(h));

        if (!hasChanges)
        {
            await transaction.CommitAsync();
            return winner;
        }

        if (loserIds.Length > 0)
        {
            // submission_id is already unique in PostgreSQL. Move, don't copy or delete submissions.
            await _context.Submissions.Where(s => loserIds.Contains(s.UserId))
                .ExecuteUpdateAsync(set => set.SetProperty(s => s.UserId, winner.Id));
            await _context.UserHandleAliases.Where(a => loserIds.Contains(a.UserId))
                .ExecuteUpdateAsync(set => set.SetProperty(a => a.UserId, winner.Id));

            // No other table has a foreign key to Core users. user_accounts/settings
            // use the separate Auth user GUID and must not be re-keyed.
            if (await _context.Submissions.AnyAsync(s => loserIds.Contains(s.UserId)))
                throw new InvalidOperationException("Submissions still refer to duplicate users.");
            await _dbSet.Where(u => loserIds.Contains(u.Id)).ExecuteDeleteAsync();
        }

        // Keep the old ID and its metadata (including DlId). The caller refreshes CF data.
        await _dbSet.Where(u => u.Id == winner.Id).ExecuteUpdateAsync(set => set
            .SetProperty(u => u.Handle, canonicalHandle)
            .SetProperty(u => u.RegistrationTimeSeconds, registrationTimeSeconds));

        foreach (var historic in historicKeys)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO user_handle_aliases (handle, user_id)
                VALUES ({historic}, {winner.Id})
                ON CONFLICT (handle) DO UPDATE SET user_id = EXCLUDED.user_id
                """);
        }

        var changedKeys = historicKeys.Append(canonicalKey).Distinct().ToArray();
        await _context.UserAccounts
            .Where(a => a.Source == Sources.Codeforces && changedKeys.Contains(a.Handle.ToLower()))
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.Handle, canonicalHandle));

        // Ranklist rows have handle strings, not user foreign keys. Rewrite verified
        // CF aliases in place, preserving row IDs, party membership order and problem results.
        await _context.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE ranklist_rows AS rr
            SET handle = CASE WHEN lower(rr.handle) = ANY({changedKeys})
                              THEN {canonicalHandle} ELSE rr.handle END,
                member_handles = ARRAY(
                    SELECT CASE WHEN lower(member) = ANY({changedKeys})
                                THEN {canonicalHandle} ELSE member END
                    FROM unnest(rr.member_handles) WITH ORDINALITY AS m(member, ord)
                    ORDER BY ord)
            WHERE EXISTS (SELECT 1 FROM contests c WHERE c.contest_id = rr.contest_id
                          AND c.source = {Sources.Codeforces})
              AND (lower(rr.handle) = ANY({changedKeys}) OR EXISTS (
                  SELECT 1 FROM unnest(rr.member_handles) AS m(member)
                  WHERE lower(member) = ANY({changedKeys})))
            """);

        winner.Handle = canonicalHandle;
        winner.RegistrationTimeSeconds = registrationTimeSeconds;
        await transaction.CommitAsync();
        return winner;
    }

    public async Task<bool> DeleteByHandleAsync(string handle)
    {
        return await _dbSet
            .Where(u => u.Handle == handle)
            .ExecuteDeleteAsync() > 0;
    }

    public async Task<User?> FindByHandleAsync(string handle, CancellationToken cancellationToken)
    {
        var normalizedHandle = handle.Trim().ToLowerInvariant();
        var current = await _dbSet.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Handle.ToLower() == normalizedHandle, cancellationToken);
        if (current is not null)
            return current;

        return await (from alias in _context.UserHandleAliases.AsNoTracking()
                      join user in _dbSet.AsNoTracking() on alias.UserId equals user.Id
                      where alias.Handle == normalizedHandle
                      select user).SingleOrDefaultAsync(cancellationToken);
    }

    public Task<User?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbSet.AsNoTracking().SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }

    public async Task<List<string>> GetHandlesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Select(u => u.Handle)
            .ToListAsync();
    }

    public Task<List<User>> GetStudentsForDlLinkAsync(CancellationToken cancellationToken)
    {
        return _dbSet
            .AsNoTracking()
            .Select(u => new User { Id = u.Id, Handle = u.Handle, DlId = u.DlId, FirstName = u.FirstName, LastName = u.LastName })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SetDlIdAsync(Guid id, long dlId, CancellationToken cancellationToken)
    {
        return await _dbSet
            .Where(u => u.Id == id && u.DlId == null)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.DlId, dlId), cancellationToken) > 0;
    }

    public async Task<List<User>> GetWithSortAsync(SortingQueryParameters parameters)
    {
        string order = parameters.SortOrder == true ? SortOrders.Asc : SortOrders.Desc;

        return await _dbSet
            .AsNoTracking()
            .OrderBy($"{parameters.SortField} {order}")
            .ToListAsync();
    }
}
