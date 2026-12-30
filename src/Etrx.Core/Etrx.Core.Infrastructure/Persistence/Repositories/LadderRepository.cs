using System.Numerics;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Domain.Expressions;
using Etrx.Core.Infrastructure.Persistence.Queries;
using Etrx.Core.Infrastructure.Persistence;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public sealed class LadderRepository(ApplicationDbContext db) : ILadderRepository
{
    public async Task<List<LadderLevel>> GetLevelsAsync(CancellationToken cancellationToken)
    {
        var difficulty = ProblemExpressions.DifficultyExpression;
        return await db.Problems.AsExpandable().Where(p => p.Contest.Division != "")
            .Select(p => new { p.Contest.Division, Difficulty = difficulty.Invoke(p) })
            .Distinct().OrderBy(p => p.Division).ThenBy(p => p.Difficulty)
            .Select(p => new LadderLevel(p.Division, p.Difficulty)).ToListAsync(cancellationToken);
    }

    public Task<List<int>> GetRatingsAsync(LadderQuery query, CancellationToken cancellationToken) =>
        GetLevel(new LadderQuery { Division = query.Division })
            .Select(p => p.Rating).Distinct().OrderBy(rating => rating).ToListAsync(cancellationToken);

    public Task<List<int>> GetDifficultiesAsync(LadderQuery query, CancellationToken cancellationToken)
    {
        var difficulty = ProblemExpressions.DifficultyExpression;
        return GetLevel(new LadderQuery { Division = query.Division, Rating = query.Rating })
            .Select(p => difficulty.Invoke(p)).Distinct().OrderBy(value => value).ToListAsync(cancellationToken);
    }

    private IQueryable<Problem> GetLevel(LadderQuery query)
    {
        var difficulty = ProblemExpressions.DifficultyExpression;
        var problems = db.Problems.AsNoTracking().AsExpandable();
        if (!string.Equals(query.Division, LadderQuery.AllDivisions, StringComparison.OrdinalIgnoreCase))
            problems = problems.Where(p => p.Contest.Division == query.Division);
        if (query.Difficulty.HasValue)
            problems = problems.Where(p => difficulty.Invoke(p) == query.Difficulty);
        var ratings = query.Rating.Distinct().ToArray();
        if (ratings.Length > 0)
            problems = problems.Where(p => ratings.Contains(p.Rating));
        return problems;
    }

    private static IQueryable<Problem> SelectTags(IQueryable<Problem> problems, string[] tags) =>
        tags.Length == 0 ? problems : problems.Where(p =>
            p.Tags.Any() && p.Tags.All(t => tags.Contains(t.Name)));

    private static IQueryable<Problem> SelectComboTags(IQueryable<Problem> problems, string[] tags)
    {
        var query = problems;
        foreach (var tag in tags)
            query = query.Where(p => p.Tags.Any(t => t.Name == tag));
        return query;
    }

    private static IQueryable<Problem> SelectByTagMode(IQueryable<Problem> problems, string[] tags,
        string tagMode, bool exactOnly = false)
    {
        if (tags.Length == 0) return problems;
        return tagMode switch
        {
            "only" => exactOnly
                ? problems.Where(p => p.Tags.Count == tags.Length && p.Tags.All(t => tags.Contains(t.Name)))
                : SelectTags(problems, tags),
            "combo" => SelectComboTags(problems, tags),
            "any" => problems.Where(p => p.Tags.Any(t => tags.Contains(t.Name))),
            _ => SelectTags(problems, tags)
        };
    }

    public async Task<LadderResponse> GetLadderAsync(LadderQuery query, CancellationToken cancellationToken, Guid? userId = null)
    {
        var level = GetLevel(query);
        var available = await level.SelectMany(p => p.Tags).GroupBy(t => t.Name)
            .Select(g => new { Name = g.Key, Priority = g.Max(t => t.Priority) })
            .OrderByDescending(t => t.Priority).ThenBy(t => t.Name)
            .Select(t => new LadderTag(t.Name, t.Priority)).ToArrayAsync(cancellationToken);

        var selectedProblems = SelectByTagMode(level, query.Tags, query.ResolveTagMode());
        var rows = await selectedProblems
            .OrderByDescending(p => p.SolvedCount).ThenBy(p => p.ContestId).ThenBy(p => p.Index)
            .Select(p => new
            {
                p.Id,
                p.ContestId,
                p.Index,
                Tags = p.Tags.Select(t => new LadderTag(t.Name, t.Priority)).ToList()
            }).ToListAsync(cancellationToken);

        var ranked = rows.SelectMany(r => r.Tags).DistinctBy(t => t.Name)
            .OrderByDescending(t => t.Priority).ThenBy(t => t.Name, StringComparer.Ordinal).ToArray();
        var bits = ranked.Select((t, i) => (t.Name, Bit: BigInteger.One << i)).ToDictionary(t => t.Name, t => t.Bit);
        var groups = rows.GroupBy(r => r.Tags.Aggregate(BigInteger.Zero, (mask, t) => mask | bits[t.Name]))
            .OrderBy(g => g.Key).ToArray();
        var page = groups.Skip(query.GroupOffset).Take(query.GroupLimit ?? int.MaxValue).ToArray();
        var solved = new HashSet<(int, string)>();
        var statuses = new Dictionary<(int, string), string>();
        if (userId.HasValue && page.Length > 0)
        {
            var contestIds = page.SelectMany(g => g).Select(r => r.ContestId).Distinct().ToArray();
            var progress = await ProblemProgressQuery.ForUser(db, userId.Value)
                .Where(p => contestIds.Contains(p.ContestId))
                .Select(p => new { p.ContestId, p.Index, p.Status }).ToListAsync(cancellationToken);
            statuses = progress.ToDictionary(p => (p.ContestId, p.Index), p => p.Status);
            solved = progress.Where(p => p.Status == ProblemStatuses.Solved)
                .Select(p => (p.ContestId, p.Index)).ToHashSet();
        }
        var tasks = new Dictionary<(int, string), LadderProblem>();
        if (query.IncludeProblems && page.Length > 0)
        {
            var ids = page.SelectMany(g => g).Select(r => r.Id).ToArray();
            var selected = await db.Problems.AsNoTracking().Where(p => ids.Contains(p.Id))
                .Select(p => new LadderProblem(p.ContestId, p.Index,
                    p.ProblemTranslations.OrderByDescending(t => t.LanguageCode == query.Lang)
                        .ThenBy(t => t.LanguageCode).Select(t => t.Name).FirstOrDefault() ?? p.Index,
                    p.Rating, p.SolvedCount, p.Contest.Gym, p.Contest.Source, false, ProblemStatuses.None))
                .ToArrayAsync(cancellationToken);
            tasks = selected.ToDictionary(p => (p.ContestId, p.Index),
                p => p with
                {
                    IsSolved = solved.Contains((p.ContestId, p.Index)),
                    Status = statuses.GetValueOrDefault((p.ContestId, p.Index), ProblemStatuses.None)
                });
        }
        return new LadderResponse(available, page.Select(g => new LadderGroup(
            ranked.Where(t => (bits[t.Name] & g.Key) != 0).Select(t => t.Name).ToArray(),
            query.IncludeProblems ? g.Where(r => tasks.ContainsKey((r.ContestId, r.Index)))
                .Select(r => tasks[(r.ContestId, r.Index)]).ToArray() : [], g.Count(),
            g.Count(r => solved.Contains((r.ContestId, r.Index))),
            g.Count(r => statuses.GetValueOrDefault((r.ContestId, r.Index)) == ProblemStatuses.Failed)))
            .ToArray(), groups.Length);
    }

    public async Task<LadderResponse> GetAllTagGroupsAsync(
        int groupOffset, int? groupLimit, CancellationToken cancellationToken)
    {
        var problemEntities = await db.Problems.AsNoTracking()
            .Where(p => p.Tags.Any())
            .Include(p => p.Tags)
            .ToListAsync(cancellationToken);
        var problems = problemEntities
            .OrderByDescending(problem => problem.SolvedCount)
            .ThenBy(problem => problem.ContestId)
            .ThenBy(problem => problem.Index, StringComparer.Ordinal)
            .Select(problem => new
            {
                problem.ContestId,
                problem.Index,
                Tags = problem.Tags.Select(tag => new LadderTag(tag.Name, tag.Priority)).ToArray()
            })
            .ToArray();

        var priorityOrder = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["implementation"] = 38, ["math"] = 37, ["strings"] = 36,
            ["matrices"] = 35, ["sortings"] = 34, ["brute force"] = 33,
            ["geometry"] = 32, ["number theory"] = 31, ["bitmasks"] = 30,
            ["chinese remainder theorem"] = 29, ["greedy"] = 28,
            ["two pointers"] = 27, ["binary search"] = 26, ["ternary search"] = 25,
            ["meet-in-the-middle"] = 24, ["dfs and similar"] = 23,
            ["combinatorics"] = 22, ["divide and conquer"] = 21, ["dp"] = 20,
            ["graphs"] = 19, ["shortest paths"] = 18, ["trees"] = 17,
            ["dsu"] = 16, ["graph matchings"] = 15, ["flows"] = 14,
            ["data structures"] = 13, ["string suffix structures"] = 12,
            ["hashing"] = 11, ["probabilities"] = 10, ["games"] = 9,
            ["*special"] = 8, ["constructive algorithms"] = 7, ["schedules"] = 6,
            ["communication"] = 5, ["expression parsing"] = 4, ["fft"] = 3,
            ["2-sat"] = 2, ["interactive"] = 1
        };

        var ranked = problems
            .SelectMany(problem => problem.Tags)
            .DistinctBy(tag => tag.Name)
            .OrderByDescending(tag => priorityOrder.GetValueOrDefault(tag.Name, 0))
            .ThenByDescending(tag => tag.Priority)
            .ThenBy(tag => tag.Name, StringComparer.Ordinal)
            .Select(tag => new LadderTag(tag.Name, priorityOrder.GetValueOrDefault(tag.Name, tag.Priority)))
            .ToArray();

        if (ranked.Length == 0)
            return new LadderResponse([], [], 0);

        var bits = ranked
            .Select((tag, index) => (tag.Name, Bit: BigInteger.One << index))
            .ToDictionary(item => item.Name, item => item.Bit, StringComparer.Ordinal);

        var groups = problems
            .GroupBy(problem => problem.Tags.Aggregate(
                BigInteger.Zero,
                (mask, tag) => mask | bits[tag.Name]))
            .OrderBy(group => group.Key)
            .ToArray();

        var offset = Math.Max(0, groupOffset);
        var limit = groupLimit is > 0 ? Math.Min(groupLimit.Value, 100) : 8;
        var page = groups.Skip(offset).Take(limit).ToArray();

        return new LadderResponse(
            ranked,
            page.Select(group => new LadderGroup(
                ranked.Where(tag => (bits[tag.Name] & group.Key) != BigInteger.Zero)
                    .Select(tag => tag.Name).ToArray(),
                [],
                group.Count(),
                0,
                0)).ToArray(),
            groups.Length);
    }

    public async Task<LadderParticipantReport> GetParticipantsAsync(LadderQuery query, bool exactTags,
        CancellationToken cancellationToken)
    {
        var tags = query.Tags.Distinct(StringComparer.Ordinal).OrderBy(t => t, StringComparer.Ordinal).ToArray();
        var level = GetLevel(query);
        var problems = exactTags
            ? level.Where(p => p.Tags.Count == tags.Length && p.Tags.All(t => tags.Contains(t.Name)))
            : SelectTags(level, tags);
        var totalProblems = await problems.CountAsync(cancellationToken);
        var accepted = await (from s in db.Submissions
                              join p in problems on new { s.ContestId, s.Index } equals new { p.ContestId, p.Index }
                              where s.Verdict == Verdicts.Ok
                              group s by new { s.UserId, s.ContestId, s.Index } into g
                              select new
                              {
                                  g.Key.UserId,
                                  g.Key.ContestId,
                                  g.Key.Index,
                                  FirstAcceptedAt = g.Min(s => s.CreationTimeSeconds)
                              })
            .ToListAsync(cancellationToken);
        var solvedTasks = await problems.Where(p => db.Submissions.Any(s => s.Verdict == Verdicts.Ok &&
                s.ContestId == p.ContestId && s.Index == p.Index))
            .Select(p => new
            {
                p.ContestId,
                p.Index,
                p.Rating,
                p.Contest.Gym,
                p.Contest.Source,
                Name = p.ProblemTranslations.OrderByDescending(t => t.LanguageCode == query.Lang)
                    .ThenBy(t => t.LanguageCode).Select(t => t.Name).FirstOrDefault() ?? p.Index
            })
            .ToDictionaryAsync(p => (p.ContestId, p.Index), cancellationToken);
        var byUser = accepted.ToLookup(s => s.UserId);
        var users = await db.Profiles.AsNoTracking()
            .Select(u => new { u.Id, u.Handle, u.FirstName, u.LastName }).ToArrayAsync(cancellationToken);
        var participants = users.Select(user =>
        {
            var solved = byUser[user.Id].OrderBy(s => s.ContestId).ThenBy(s => s.Index, StringComparer.Ordinal)
                .Select(s =>
                {
                    var task = solvedTasks[(s.ContestId, s.Index)];
                    return new LadderSolvedProblem(task.ContestId, task.Index, task.Name, task.Rating,
                        task.Gym, task.Source, s.FirstAcceptedAt);
                }).ToArray();
            return new LadderParticipantResult(user.Handle, user.FirstName, user.LastName, solved.Length, solved);
        }).OrderByDescending(u => u.SolvedCount).ThenBy(u => u.Handle, StringComparer.Ordinal).ToArray();
        return new LadderParticipantReport(query.Division, query.Difficulty, query.Rating, tags,
            exactTags, totalProblems, participants);
    }

    public async Task<LadderReportResponse> GetReportAsync(LadderQuery query, bool exactTags,
        CancellationToken cancellationToken)
    {
        var level = GetLevel(query);
        var available = await level.SelectMany(p => p.Tags).GroupBy(t => t.Name)
            .Select(g => new { Name = g.Key, Priority = g.Max(t => t.Priority) })
            .OrderByDescending(t => t.Priority).ThenBy(t => t.Name)
            .Select(t => new LadderTag(t.Name, t.Priority)).ToArrayAsync(cancellationToken);

        var tags = query.Tags.Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.Ordinal).ToArray();
        var problems = tags.Length == 0
            ? exactTags
                ? level.Where(p => !p.Tags.Any())
                : level.Where(p => false)
            : exactTags
                ? level.Where(p => p.Tags.Count == tags.Length && p.Tags.All(t => tags.Contains(t.Name)))
                : SelectByTagMode(level, tags, query.ResolveTagMode(), exactOnly: true);

        var taskRows = await problems
            .Select(p => new
            {
                p.ContestId,
                p.Index,
                p.Rating,
                p.Contest.Gym,
                p.Contest.Source,
                Name = p.ProblemTranslations.OrderByDescending(t => t.LanguageCode == query.Lang)
                    .ThenBy(t => t.LanguageCode).Select(t => t.Name).FirstOrDefault() ?? p.Index
            })
            .ToListAsync(cancellationToken);

        var tasks = taskRows
            .OrderBy(t => t.Rating)
            .ThenBy(t => t.ContestId)
            .ThenBy(t => t.Index, StringComparer.Ordinal)
            .Select(t => new LadderReportTask(t.ContestId, t.Index, t.Name, t.Rating, t.Gym, t.Source))
            .ToArray();

        var keys = tasks.Select(t => (t.ContestId, t.Index)).ToHashSet();
        var contestIds = tasks.Select(t => t.ContestId).Distinct().ToArray();
        var submissionRows = contestIds.Length == 0
            ? []
            : await db.Submissions.AsNoTracking()
                .Where(s => contestIds.Contains(s.ContestId))
                .Select(s => new { s.UserId, s.ContestId, s.Index, s.Verdict, s.CreationTimeSeconds, s.SubmissionId })
                .ToListAsync(cancellationToken);

        var failedVerdicts = ProblemStatuses.FailedVerdicts.ToHashSet(StringComparer.Ordinal);
        var attemptsByUserProblem = new Dictionary<(Guid UserId, int ContestId, string Index), ProblemAttempts>();
        foreach (var group in submissionRows.Where(s => keys.Contains((s.ContestId, s.Index)))
                     .GroupBy(s => (s.UserId, s.ContestId, s.Index)))
        {
            ulong? firstAcceptedId = null;
            ulong? lastFailedId = null;
            var failedBefore = 0;
            var failedTotal = 0;
            var attemptTotal = 0;
            foreach (var submission in group.OrderBy(s => s.CreationTimeSeconds).ThenBy(s => s.SubmissionId))
            {
                if (submission.Verdict == Verdicts.Ok)
                {
                    attemptTotal++;
                    firstAcceptedId ??= submission.SubmissionId;
                }
                else if (submission.Verdict is not null && failedVerdicts.Contains(submission.Verdict))
                {
                    attemptTotal++;
                    failedTotal++;
                    lastFailedId = submission.SubmissionId;
                    if (firstAcceptedId is null) failedBefore++;
                }
            }

            if (firstAcceptedId is not null || failedTotal > 0)
                attemptsByUserProblem[group.Key] = new ProblemAttempts(firstAcceptedId, lastFailedId, failedBefore, failedTotal, attemptTotal);
        }

        var users = await db.Profiles.AsNoTracking()
            .Select(u => new { u.Id, u.Handle, u.FirstName, u.LastName, u.Grade, u.Rating })
            .ToArrayAsync(cancellationToken);

        var rowData = users.Select(user =>
        {
            var cells = new string[tasks.Length];
            var attemptCounts = new int[tasks.Length];
            var attemptTotals = new int[tasks.Length];
            var solvedSubmissionIds = new ulong?[tasks.Length];
            var failedSubmissionIds = new ulong?[tasks.Length];
            var solvedCount = 0;
            var failedCount = 0;
            for (var i = 0; i < tasks.Length; i++)
            {
                var key = (user.Id, tasks[i].ContestId, tasks[i].Index);
                if (!attemptsByUserProblem.TryGetValue(key, out var attempts))
                {
                    cells[i] = ProblemStatuses.None;
                    continue;
                }

                attemptTotals[i] = attempts.TotalAttempts;
                if (attempts.FirstAcceptedId is { } acceptedId)
                {
                    cells[i] = ProblemStatuses.Solved;
                    attemptCounts[i] = attempts.FailedBefore;
                    solvedSubmissionIds[i] = acceptedId;
                    solvedCount++;
                }
                else
                {
                    cells[i] = ProblemStatuses.Failed;
                    attemptCounts[i] = attempts.FailedCount;
                    failedSubmissionIds[i] = attempts.LastFailedSubmissionId;
                    failedCount++;
                }
            }
            return new ReportRow(user.Handle, user.FirstName, user.LastName, user.Grade, user.Rating, solvedCount, failedCount,
                cells, attemptCounts, attemptTotals, solvedSubmissionIds, failedSubmissionIds);
        }).ToArray();

        Array.Sort(rowData, (left, right) =>
        {
            var bySolved = right.SolvedCount.CompareTo(left.SolvedCount);
            if (bySolved != 0) return bySolved;

            // With the same number of solved problems, the harder solved set wins.
            for (var i = tasks.Length - 1; i >= 0; i--)
            {
                var leftSolved = left.Cells[i] == ProblemStatuses.Solved;
                var rightSolved = right.Cells[i] == ProblemStatuses.Solved;
                if (leftSolved != rightSolved) return leftSolved ? -1 : 1;
            }

            // On the same place fewer extra attempts (TotalAttempts - SolvedCount) go first.
            var leftExtraAttempts = left.AttemptTotals.Sum() - left.SolvedCount;
            var rightExtraAttempts = right.AttemptTotals.Sum() - right.SolvedCount;
            var byExtraAttempts = leftExtraAttempts.CompareTo(rightExtraAttempts);
            if (byExtraAttempts != 0) return byExtraAttempts;

            var leftName = $"{left.LastName} {left.FirstName}".Trim();
            var rightName = $"{right.LastName} {right.FirstName}".Trim();
            var byName = string.Compare(leftName, rightName, StringComparison.OrdinalIgnoreCase);
            return byName != 0
                ? byName
                : string.Compare(left.Handle, right.Handle, StringComparison.OrdinalIgnoreCase);
        });

        // Do not render columns nobody touched and rows without any solved/failed cell.
        var activeColumns = Enumerable.Range(0, tasks.Length)
            .Where(i => rowData.Any(r => r.Cells[i] != ProblemStatuses.None))
            .ToArray();
        if (activeColumns.Length != tasks.Length)
        {
            tasks = activeColumns.Select(i => tasks[i]).ToArray();
            rowData = rowData.Select(r => r with
            {
                Cells = activeColumns.Select(i => r.Cells[i]).ToArray(),
                AttemptCounts = activeColumns.Select(i => r.AttemptCounts[i]).ToArray(),
                AttemptTotals = activeColumns.Select(i => r.AttemptTotals[i]).ToArray(),
                SolvedSubmissionIds = activeColumns.Select(i => r.SolvedSubmissionIds[i]).ToArray(),
                FailedSubmissionIds = activeColumns.Select(i => r.FailedSubmissionIds[i]).ToArray()
            }).ToArray();
        }
        rowData = rowData.Where(r => r.SolvedCount > 0 || r.FailedCount > 0).ToArray();
        var rows = rowData.Select(r => new LadderReportRow(r.Handle, r.FirstName, r.LastName, r.Grade, r.Rating,
            r.SolvedCount, r.FailedCount, r.AttemptTotals.Sum(), r.Cells, r.AttemptCounts, r.SolvedSubmissionIds,
            r.FailedSubmissionIds)).ToArray();

        return new LadderReportResponse(query.Division, query.Rating, query.Difficulty, tags,
            exactTags, query.Lang, tasks.Length, available, tasks, rows);
    }

    private sealed record ProblemAttempts(ulong? FirstAcceptedId, ulong? LastFailedSubmissionId, int FailedBefore,
        int FailedCount, int TotalAttempts);

    private sealed record ReportRow(string Handle, string FirstName, string LastName, int Grade, int Rating, int SolvedCount,
        int FailedCount, string[] Cells, int[] AttemptCounts, int[] AttemptTotals, ulong?[] SolvedSubmissionIds,
        ulong?[] FailedSubmissionIds);

    public Task<List<LadderStatistic>> GetStatisticsAsync(LadderQuery query, CancellationToken cancellationToken)
    {
        var level = GetLevel(query);
        var problems = SelectByTagMode(level, query.Tags, query.ResolveTagMode());
        var submissions = from s in db.Submissions
                          join p in problems on new { s.ContestId, s.Index } equals new { p.ContestId, p.Index }
                          select new { s.User.Handle, s.ContestId, s.Index, s.Verdict, s.CreationTimeSeconds };
        return submissions.GroupBy(s => new { s.Handle, s.ContestId, s.Index })
            .OrderBy(g => g.Key.Handle).ThenBy(g => g.Key.ContestId).ThenBy(g => g.Key.Index)
            .Select(g => new LadderStatistic(g.Key.Handle, g.Key.ContestId, g.Key.Index, g.Count(),
                g.Any(s => s.Verdict == Verdicts.Ok),
                g.Min(s => s.Verdict == Verdicts.Ok ? (long?)s.CreationTimeSeconds : null),
                g.Max(s => s.CreationTimeSeconds))).ToListAsync(cancellationToken);
    }
}