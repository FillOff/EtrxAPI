using System.Linq.Dynamic.Core;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Domain.Expressions;
using Etrx.Core.Infrastructure.Persistence;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class SubmissionsRepository : GenericRepository<Submission>, ISubmissionsRepository
{
    public SubmissionsRepository(ApplicationDbContext context)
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
            .GroupBy(s => new { s.User.Handle, s.User.LastName, s.User.FirstName, s.User.Rating })
            .Select(g => new GetUsersProtocolsResponseDto
            {
                Handle = g.Key.Handle,
                UserName = g.Key.LastName + " " + g.Key.FirstName,
                Rating = g.Key.Rating,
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
                equals new { problem.ContestId, problem.Index } into problems
            from problem in problems.DefaultIfEmpty()
            select new
            {
                user.Handle, user.FirstName, user.LastName, UserRating = user.Rating,
                submission.ContestId, submission.Index, submission.ParticipantType,
                Division = contest == null ? null : contest.Division,
                ProblemRating = problem == null ? (int?)null : problem.Rating,
                ProblemName = problem == null ? null : problem.ProblemTranslations
                    .OrderByDescending(t => t.LanguageCode == "ru")
                    .ThenBy(t => t.LanguageCode)
                    .Select(t => t.Name).FirstOrDefault(),
                Gym = contest != null && contest.Gym,
                Source = contest == null ? string.Empty : contest.Source
            };

        var rows = await query.Distinct().ToListAsync(cancellationToken);
        return rows.Select(r => new ProtocolResultFactDto(r.Handle, r.FirstName, r.LastName,
            r.UserRating, r.ContestId, r.Index, r.ParticipantType, r.Division, r.ProblemRating, r.ProblemName,
            r.Gym, r.Source)).ToList();
    }

    public async Task<List<ProtocolStandingsFactDto>> GetStandingsFactsAsync(
        long unixFrom, long unixUntil, int? contestId, CancellationToken cancellationToken = default)
    {
        var submissions = _context.Submissions.AsNoTracking().Where(s =>
            s.CreationTimeSeconds >= unixFrom && s.CreationTimeSeconds < unixUntil &&
            (s.ParticipantType == ParticipantTypes.Contestant ||
             s.ParticipantType == ParticipantTypes.Virtual ||
             s.ParticipantType == ParticipantTypes.OutOfCompetition ||
             s.ParticipantType == ParticipantTypes.Practice));
        if (contestId.HasValue)
            submissions = submissions.Where(s => s.ContestId == contestId.Value);

        var query =
            from submission in submissions
            join user in _context.Profiles.AsNoTracking() on submission.UserId equals user.Id
            join contest in _context.Contests.AsNoTracking()
                on submission.ContestId equals contest.ContestId into contests
            from contest in contests.DefaultIfEmpty()
            join problem in _context.Problems.AsNoTracking()
                on new { submission.ContestId, submission.Index }
                equals new { problem.ContestId, problem.Index } into problems
            from problem in problems.DefaultIfEmpty()
            select new
            {
                user.Handle, user.FirstName, user.LastName, Rating = user.Rating, user.Grade,
                submission.ContestId, submission.Index, submission.CreationTimeSeconds,
                submission.SubmissionId, submission.Verdict, submission.ParticipantType,
                Division = contest == null ? null : contest.Division,
                ProblemName = problem == null ? null : problem.ProblemTranslations
                    .Where(t => !string.IsNullOrWhiteSpace(t.Name))
                    .OrderBy(t => t.LanguageCode == "ru" ? 0 : t.LanguageCode == "en" ? 1 : 2)
                    .Select(t => t.Name).FirstOrDefault()
            };

        var rows = await query.OrderBy(r => r.CreationTimeSeconds)
            .ThenBy(r => r.SubmissionId).ToListAsync(cancellationToken);
        return rows.Select(r => new ProtocolStandingsFactDto(
            r.Handle, r.FirstName, r.LastName, r.Rating, r.Grade, r.ContestId,
            r.Index, r.ProblemName, r.CreationTimeSeconds, r.SubmissionId,
            r.Verdict, r.ParticipantType, r.Division)).ToList();
    }

    public async Task<List<ProtocolTagResultFactDto>> GetTagResultFactsAsync(
        long unixFrom, long unixUntil, GetTagResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var selectedTags = dto.Tags.Distinct(StringComparer.Ordinal).ToArray();
        if (selectedTags.Length == 0)
            return [];

        var difficulty = ProblemExpressions.DifficultyExpression;
        var problems = _context.Problems.AsNoTracking().AsExpandable();
        if (!string.IsNullOrWhiteSpace(dto.Division) &&
            !string.Equals(dto.Division, "ALL", StringComparison.OrdinalIgnoreCase))
            problems = problems.Where(p => p.Contest.Division == dto.Division);
        if (dto.Rating.HasValue)
            problems = problems.Where(p => p.Rating == dto.Rating.Value);
        if (dto.Difficulty.HasValue)
            problems = problems.Where(p => difficulty.Invoke(p) == dto.Difficulty.Value);

        problems = problems.Where(p => p.Tags.Any() && p.Tags.All(t => selectedTags.Contains(t.Name)));
        if (dto.ExactTags)
            problems = problems.Where(p => p.Tags.Count == selectedTags.Length);

        var problemDetails = await problems
            .Include(p => p.Tags)
            .Include(p => p.ProblemTranslations)
            .Include(p => p.Contest)
            .ToListAsync(cancellationToken);
        if (problemDetails.Count == 0)
            return [];

        var problemLookup = problemDetails.ToDictionary(
            p => (p.ContestId, p.Index),
            p => new
            {
                Tag = string.Join(" + ", p.Tags
                    .OrderByDescending(t => t.Priority)
                    .ThenBy(t => t.Name, StringComparer.Ordinal)
                    .Select(t => t.Name)),
                p.Rating,
                Gym = p.Contest.Gym,
                Source = p.Contest.Source,
                Name = p.ProblemTranslations
                    .Where(t => !string.IsNullOrWhiteSpace(t.Name))
                    .OrderBy(t => t.LanguageCode == "ru" ? 0 : t.LanguageCode == "en" ? 1 : 2)
                    .Select(t => t.Name).FirstOrDefault()
            });

        var submissions = _context.Submissions.AsNoTracking()
            .Where(s => s.Verdict == Verdicts.Ok);
        if (!dto.AllTime)
            submissions = submissions.Where(s =>
                s.CreationTimeSeconds >= unixFrom && s.CreationTimeSeconds < unixUntil);
        if (dto.ContestId.HasValue)
            submissions = submissions.Where(s => s.ContestId == dto.ContestId.Value);

        var accepted = await (
            from submission in submissions
            join problem in problems
                on new { submission.ContestId, submission.Index } equals new { problem.ContestId, problem.Index }
            join user in _context.Profiles.AsNoTracking() on submission.UserId equals user.Id
            select new
            {
                user.Handle,
                Name = (user.LastName + " " + user.FirstName).Trim(),
                user.Rating,
                submission.ContestId,
                submission.Index
            }).Distinct().ToListAsync(cancellationToken);

        return accepted
            .Where(r => problemLookup.ContainsKey((r.ContestId, r.Index)))
            .Select(r =>
            {
                var problem = problemLookup[(r.ContestId, r.Index)];
                return new ProtocolTagResultFactDto(r.Handle, r.Name, r.Rating, problem.Tag,
                    r.ContestId, r.Index, problem.Rating, problem.Name, problem.Gym, problem.Source);
            })
            .DistinctBy(r => (r.Handle, r.Tag, r.ContestId, r.Index))
            .ToList();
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

    public async Task<List<ProtocolTaskSubmissionDto>> GetUserTasksProtocolAsync(string handle,
        IReadOnlyCollection<(int ContestId, string Index)> tasks, CancellationToken cancellationToken = default)
    {
        if (tasks is null || tasks.Count == 0)
        {
            return [];
        }

        var taskSet = tasks.ToHashSet();
        var contestIds = tasks.Select(task => task.ContestId).Distinct().ToList();
        var rows = await (
            from submission in _dbSet.AsNoTracking()
            join user in _context.Profiles.AsNoTracking() on submission.UserId equals user.Id
            join contest in _context.Contests.AsNoTracking()
                on submission.ContestId equals contest.ContestId into contests
            from contest in contests.DefaultIfEmpty()
            join problem in _context.Problems.AsNoTracking()
                on new { submission.ContestId, submission.Index }
                equals new { problem.ContestId, problem.Index } into problems
            from problem in problems.DefaultIfEmpty()
            where user.Handle == handle && contestIds.Contains(submission.ContestId)
            select new
            {
                submission.SubmissionId,
                submission.ContestId,
                submission.Index,
                submission.Verdict,
                submission.CreationTimeSeconds,
                submission.ParticipantType,
                submission.ProgrammingLanguage,
                Gym = contest != null && contest.Gym,
                Source = contest == null ? string.Empty : contest.Source,
                ProblemName = problem == null ? null : problem.ProblemTranslations
                    .Where(t => !string.IsNullOrWhiteSpace(t.Name))
                    .OrderBy(t => t.LanguageCode == "ru" ? 0 : t.LanguageCode == "en" ? 1 : 2)
                    .Select(t => t.Name).FirstOrDefault()
            }).ToListAsync(cancellationToken);

        return rows
            .Where(row => taskSet.Contains((row.ContestId, row.Index)))
            .OrderBy(row => row.CreationTimeSeconds)
            .ThenBy(row => row.ContestId)
            .ThenBy(row => row.Index, StringComparer.Ordinal)
            .ThenBy(row => row.SubmissionId)
            .Select(row => new ProtocolTaskSubmissionDto(row.SubmissionId, row.ContestId, row.Index,
                row.ProblemName, row.Gym, row.Source, row.CreationTimeSeconds, row.ParticipantType,
                row.ProgrammingLanguage, row.Verdict))
            .ToList();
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
