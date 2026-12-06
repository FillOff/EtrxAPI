using Etrx.Application.Constants;
using Etrx.Application.Dtos.Submissions;
using Etrx.Application.Queries;
using Etrx.Application.Repositories;
using Etrx.Domain.Models;
using Etrx.Persistence.Databases;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using Etrx.Domain.Expressions;
using LinqKit;

namespace Etrx.Persistence.Repositories;

public class SubmissionsRepository : GenericRepository<Submission>, ISubmissionsRepository
{
    public SubmissionsRepository(EtrxDbContext context)
        : base(context)
    { }

    public override async Task<List<Submission>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.User)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetByContestIdAsync(int contestId)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(s => s.ContestId == contestId)
            .ToListAsync();
    }

    public async Task<List<string>> GetUserParticipantTypesAsync(string handle)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.User)
            .Where(s => s.User.Handle == handle)
            .Select(s => s.ParticipantType)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<GetUsersProtocolsResponseDto>> GetUsersProtocolAsync(long unixFrom, long unixTo, int? contestId)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(s =>
                s.CreationTimeSeconds >= unixFrom &&
                s.CreationTimeSeconds <= unixTo);

        if (contestId is not null)
        {
            query = query.Where(s => s.ContestId == contestId);
        }

        var groupedData = query
            .GroupBy(s => new { s.User.Handle, s.User.LastName, s.User.FirstName })
            .Select(g => new GetUsersProtocolsResponseDto
            {
                Handle = g.Key.Handle,
                UserName = g.Key.LastName + " " + g.Key.FirstName,
                ContestsCount = g
                    .Select(s => s.ContestId)
                    .Distinct()
                    .Count(),
                SolvedCount = g
                    .Where(s => s.Verdict == Verdicts.Ok)
                    .Select(s => s.ContestId.ToString() + "_" + s.Index)
                    .Distinct()
                    .Count(),
                LastTime = g
                    .Max(g => g.CreationTimeSeconds)
            })
            .OrderByDescending(res => res.LastTime);

        return await groupedData.ToListAsync();
    }

    public async Task<List<ProtocolResultFactDto>> GetResultFactsAsync(
        long unixFrom, long unixUntil, int? contestId, CancellationToken cancellationToken = default)
    {
        var accepted = _context.Submissions.AsNoTracking().Where(s =>
            s.CreationTimeSeconds >= unixFrom && s.CreationTimeSeconds < unixUntil
            && s.Verdict == Verdicts.Ok
            && (s.ParticipantType == ParticipantTypes.Contestant
                || s.ParticipantType == ParticipantTypes.Virtual
                || s.ParticipantType == ParticipantTypes.OutOfCompetition
                || s.ParticipantType == ParticipantTypes.Practice));
        if (contestId.HasValue)
            accepted = accepted.Where(s => s.ContestId == contestId.Value);

        var query =
            from submission in accepted
            join user in _context.Profiles.AsNoTracking() on submission.UserId equals user.Id
            join contest in _context.Contests.AsNoTracking()
                on submission.ContestId equals contest.ContestId into contests
            from contest in contests.DefaultIfEmpty()
            join problem in _context.Problems.AsNoTracking()
                on new { submission.ContestId, submission.Index }
                equals new { problem.ContestId, problem.Index } into loadedProblems
            from problem in loadedProblems.DefaultIfEmpty()
            select new
            {
                user.Handle, user.FirstName, user.LastName, UserRating = user.Rating,
                submission.ContestId, submission.Index, submission.ParticipantType,
                Division = contest == null ? null : contest.Division,
                ProblemRating = problem == null ? (int?)null : problem.Rating
            };

        var rows = await query.Distinct().ToListAsync(cancellationToken);

        var contestIds = rows.Select(r => r.ContestId).Distinct().ToList();
        var problemKeys = rows
            .Select(r => (r.ContestId, r.Index))
            .ToHashSet();

        List<Problem> problems = !contestIds.Any()
            ? new List<Problem>()
            : await _context.Problems
                .AsNoTracking()
                .Include(p => p.ProblemTranslations)
                .Where(p => contestIds.Contains(p.ContestId))
                .ToListAsync(cancellationToken);

        var problemNames = problems
            .Where(p => problemKeys.Contains((p.ContestId, p.Index)))
            .ToDictionary(
                p => (p.ContestId, p.Index),
                p => p.ProblemTranslations
                    .Where(t => !string.IsNullOrWhiteSpace(t.Name))
                    .OrderBy(t => t.LanguageCode == "ru" ? 0 : t.LanguageCode == "en" ? 1 : 2)
                    .Select(t => t.Name)
                    .FirstOrDefault());

        return rows.Select(r => new ProtocolResultFactDto(r.Handle, r.FirstName, r.LastName,
            r.UserRating, r.ContestId, r.Index, r.ParticipantType, r.Division,
            r.ProblemRating,
            problemNames.GetValueOrDefault((r.ContestId, r.Index)))).ToList();
    }

    public async Task<List<ProtocolTagResultFactDto>> GetTagResultFactsAsync(
        long unixFrom, long unixUntil, GetTagResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Division) || dto.Tags.Length == 0)
            return [];

        var difficulty = ProblemExpressions.DifficultyExpression;
        var problems = _context.Problems.AsNoTracking().AsExpandable()
            .Where(p => p.Contest.Division == dto.Division);
        if (dto.Rating.HasValue)
            problems = problems.Where(p => p.Rating == dto.Rating.Value);
        if (dto.Difficulty.HasValue)
            problems = problems.Where(p => difficulty.Invoke(p) == dto.Difficulty.Value);

        var tags = dto.Tags.Distinct(StringComparer.Ordinal).ToArray();
        var submissions = _context.Submissions.AsNoTracking().Where(s =>
            s.CreationTimeSeconds >= unixFrom && s.CreationTimeSeconds < unixUntil &&
            s.Verdict == Verdicts.Ok);
        if (dto.ContestId.HasValue)
            submissions = submissions.Where(s => s.ContestId == dto.ContestId.Value);

        var query =
            from submission in submissions
            join problem in problems
                on new { submission.ContestId, submission.Index } equals new { problem.ContestId, problem.Index }
            join user in _context.Profiles.AsNoTracking() on submission.UserId equals user.Id
            from tag in problem.Tags
            where tags.Contains(tag.Name)
            select new ProtocolTagResultFactDto(
                user.Handle, (user.LastName + " " + user.FirstName).Trim(), user.Rating,
                tag.Name, problem.ContestId, problem.Index, problem.Rating,
                problem.ProblemTranslations.Where(t => !string.IsNullOrWhiteSpace(t.Name))
                    .OrderBy(t => t.LanguageCode == "ru" ? 0 : t.LanguageCode == "en" ? 1 : 2)
                    .Select(t => t.Name).FirstOrDefault());

        var rows = await query.ToListAsync(cancellationToken);
        return rows.DistinctBy(r => (r.Handle, r.Tag, r.ContestId, r.Index)).ToList();
    }

    public async Task<List<GetUserProtocolResponseDto>> GetUserProtocolAsync(string handle, long unixFrom, long unixTo)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.User)
            .Where(s =>
                s.User.Handle == handle &&
                s.CreationTimeSeconds >= unixFrom &&
                s.CreationTimeSeconds <= unixTo)
            .GroupBy(s => s.ContestId)
            .Select(g => new GetUserProtocolResponseDto
            {
                ContestId = g.Key,
                SolvedCount = g
                    .Where(s => s.Verdict == Verdicts.Ok)
                    .Select(s => s.Index)
                    .Distinct()
                    .Count(),
                LastTime = g.Max(g => g.CreationTimeSeconds)
            })
            .OrderByDescending(dto => dto.LastTime)
            .ThenByDescending(dto => dto.ContestId)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetUserContestProtocolAsync(string handle, int contestId, long unixFrom, long unixTo)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.User)
            .Where(s =>
                s.User.Handle == handle &&
                s.ContestId == contestId &&
                s.CreationTimeSeconds >= unixFrom &&
                s.CreationTimeSeconds <= unixTo)
            .OrderBy(s => s.Index)
            .ThenByDescending(s => s.CreationTimeSeconds)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetBySubmissionIdsAsync(List<ulong> submissionIds)
    {
        if (submissionIds is null || submissionIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .AsNoTracking()
            .Where(s => submissionIds.Contains(s.SubmissionId))
            .ToListAsync();
    }

}
