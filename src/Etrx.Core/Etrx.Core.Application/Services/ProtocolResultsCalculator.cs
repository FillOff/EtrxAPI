using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Submissions;

namespace Etrx.Core.Application.Services;

public static class ProtocolResultsCalculator
{
    public static readonly string[] Divisions = ["ALL", "Div1", "Div2", "Div3", "Div4", "NONE"];
    public static readonly string[] Types =
    [ParticipantTypes.Contestant, ParticipantTypes.Virtual,
        ParticipantTypes.OutOfCompetition, ParticipantTypes.Practice];

    public static List<DivisionResultResponseDto> Results(
        IEnumerable<ProtocolResultFactDto> facts, string division, string participantType)
    {
        return Filter(facts, division, participantType)
            .GroupBy(f => f.Handle)
            .Select(group =>
            {
                var user = group.First();
                var problems = group.DistinctBy(f => (f.ContestId, f.Index)).ToList();
                var ratings = problems.Where(f => f.ProblemRating > 0)
                    .Select(f => f.ProblemRating!.Value).ToList();
                return new DivisionResultResponseDto
                {
                    Handle = user.Handle,
                    Name = $"{user.LastName} {user.FirstName}".Trim(),
                    Rating = user.UserRating,
                    SolvedCount = problems.Count,
                    RatedProblemCount = ratings.Count,
                    AverageProblemRating = ratings.Count == 0 ? 0 : ratings.Average()
                };
            })
            .OrderByDescending(r => r.SolvedCount)
            .ThenByDescending(r => r.AverageProblemRating)
            .ThenByDescending(r => r.Rating)
            .ThenBy(r => r.Handle, StringComparer.Ordinal)
            .ToList();
    }


    public static ProtocolStandingsResponseDto Standings(IEnumerable<ProtocolStandingsFactDto> source, string division = "ALL")
    {
        var facts = source.Where(f => Types.Contains(f.ParticipantType)
            && (division == "ALL"
                || (division == "NONE" ? IsNoDivision(f.Division)
                    : string.Equals(f.Division?.Trim(), division, StringComparison.OrdinalIgnoreCase))))
            .OrderBy(f => f.CreationTimeSeconds).ThenBy(f => f.SubmissionId).ToList();
        var tasks = facts.GroupBy(f => (f.ContestId, f.Index))
            .Select(g => new ProtocolStandingsTaskDto(g.Key.ContestId, g.Key.Index,
                g.Select(x => x.ProblemName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))))
            .OrderBy(t => t.ContestId).ThenBy(t => t.Index, StringComparer.OrdinalIgnoreCase).ToList();
        var taskIndexes = tasks.Select((task, index) => (Key: (task.ContestId, task.Index), index))
            .ToDictionary(x => x.Key, x => x.index);

        var calculated = facts.GroupBy(f => f.Handle, StringComparer.OrdinalIgnoreCase).Select(group =>
        {
            var user = group.First();
            var byTask = group.GroupBy(f => (f.ContestId, f.Index)).ToDictionary(
                g => g.Key, g => g.OrderBy(x => x.CreationTimeSeconds).ThenBy(x => x.SubmissionId).ToList());
            var results = Enumerable.Range(0, tasks.Count)
                .Select(_ => new ProtocolStandingsCellDto("", "empty", 0)).ToArray();
            foreach (var pair in byTask)
            {
                var attempts = pair.Value;
                var acceptedIndex = attempts.FindIndex(a => string.Equals(a.Verdict, Verdicts.Ok, StringComparison.OrdinalIgnoreCase));
                var cell = acceptedIndex >= 0
                    ? new ProtocolStandingsCellDto(acceptedIndex == 0 ? "+" : $"+{acceptedIndex}", "solved", attempts.Count)
                    : new ProtocolStandingsCellDto($"-{attempts.Count}", "attempted", attempts.Count);
                results[taskIndexes[pair.Key]] = cell;
            }
            var solved = byTask.Values.Count(attempts => attempts.Any(a =>
                string.Equals(a.Verdict, Verdicts.Ok, StringComparison.OrdinalIgnoreCase)));
            return new
            {
                user.Handle, Name = $"{user.LastName} {user.FirstName}".Trim(), user.Rating, user.Grade,
                Solved = solved, TotalAttempts = group.Count(), Results = (IReadOnlyList<ProtocolStandingsCellDto>)results
            };
        }).OrderByDescending(r => r.Solved).ThenBy(r => r.TotalAttempts)
          .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Handle, StringComparer.Ordinal).ToList();

        var rows = new List<ProtocolStandingsRowDto>(calculated.Count);
        var place = 0;
        var previousSolved = -1;
        var previousAttempts = -1;
        for (var i = 0; i < calculated.Count; i++)
        {
            var row = calculated[i];
            if (row.Solved != previousSolved || row.TotalAttempts != previousAttempts)
                place = i + 1;
            rows.Add(new ProtocolStandingsRowDto(place, row.Handle, row.Name, row.Rating,
                row.Grade, row.Solved, row.TotalAttempts, row.Results));
            previousSolved = row.Solved;
            previousAttempts = row.TotalAttempts;
        }
        return new ProtocolStandingsResponseDto(tasks, rows);
    }

    public static List<ProtocolUserMatrixResponseDto> UserMatrix(IEnumerable<ProtocolResultFactDto> facts)
    {
        var rows = facts.Where(f => Types.Contains(f.ParticipantType)).ToList();
        return rows.GroupBy(f => f.Handle).Select(group =>
        {
            var user = group.First();
            int Count(string division) => group
                .Where(f => division == "ALL" || string.Equals(f.Division?.Trim(), division, StringComparison.OrdinalIgnoreCase))
                .DistinctBy(f => (f.ContestId, f.Index)).Count();
            return new ProtocolUserMatrixResponseDto
            {
                Handle = user.Handle,
                Name = $"{user.LastName} {user.FirstName}".Trim(),
                Rating = user.UserRating,
                All = Count("ALL"), Div1 = Count("Div1"), Div2 = Count("Div2"),
                Div3 = Count("Div3"), Div4 = Count("Div4")
            };
        })
        .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Handle, StringComparer.Ordinal).ToList();
    }

    public static List<ProtocolUserTypeMatrixResponseDto> UserTypeMatrix(
        IEnumerable<ProtocolResultFactDto> facts, string division)
    {
        var rows = Filter(facts, division, ParticipantTypes.All).ToList();
        return rows.GroupBy(f => f.Handle).Select(group =>
        {
            var user = group.First();
            int Count(string type) => group.Where(f => f.ParticipantType == type)
                .DistinctBy(f => (f.ContestId, f.Index)).Count();
            var contestant = Count(ParticipantTypes.Contestant);
            var virtualCount = Count(ParticipantTypes.Virtual);
            var outCount = Count(ParticipantTypes.OutOfCompetition);
            var practice = Count(ParticipantTypes.Practice);
            return new ProtocolUserTypeMatrixResponseDto
            {
                Handle = user.Handle, Name = $"{user.LastName} {user.FirstName}".Trim(),
                Rating = user.UserRating, Contestant = contestant, Virtual = virtualCount,
                OutOfCompetition = outCount, Practice = practice,
                Total = group.DistinctBy(f => (f.ContestId, f.Index)).Count()
            };
        })
        .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Handle, StringComparer.Ordinal).ToList();
    }

    public static List<ProtocolTaskDetailResponseDto> Tasks(
        IEnumerable<ProtocolResultFactDto> facts, string handle, string division, string participantType)
    {
        return Filter(facts, division, participantType)
            .Where(f => string.Equals(f.Handle, handle, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(f => (f.ContestId, f.Index))
            .OrderBy(f => f.ContestId)
            .ThenBy(f => f.Index, StringComparer.OrdinalIgnoreCase)
            .Select(f => new ProtocolTaskDetailResponseDto
            {
                Handle = f.Handle,
                ContestId = f.ContestId,
                Index = f.Index,
                ProblemRating = f.ProblemRating,
                ProblemName = f.ProblemName
            })
            .ToList();
    }

    public static List<ProtocolSummaryResponseDto> Summary(IReadOnlyList<ProtocolResultFactDto> facts)
    {
        return Types.SelectMany(type => Divisions.Select(division =>
        {
            var filtered = Filter(facts, division, type).ToList();
            return new ProtocolSummaryResponseDto(type, division,
                filtered.DistinctBy(f => (f.Handle, f.ContestId, f.Index)).Count(),
                filtered.Select(f => f.Handle).Distinct().Count());
        })).ToList();
    }

    private static bool IsNoDivision(string? division)
    {
        var value = division?.Trim();
        return string.IsNullOrEmpty(value) || value == "-" || value == "—";
    }

    private static IEnumerable<ProtocolResultFactDto> Filter(
        IEnumerable<ProtocolResultFactDto> facts, string division, string type) =>
        facts.Where(f => Types.Contains(f.ParticipantType)
            && (type == ParticipantTypes.All || f.ParticipantType == type)
            && (division == "ALL" || string.Equals(f.Division?.Trim(), division,
                StringComparison.OrdinalIgnoreCase)));
}
