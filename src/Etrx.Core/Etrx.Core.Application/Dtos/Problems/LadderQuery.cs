using System.ComponentModel.DataAnnotations;
using Etrx.Core.Application.Constants;

namespace Etrx.Core.Application.Dtos.Problems;

public sealed class LadderQuery
{
    public const string AllDivisions = "ALL";

    [Required] public string Division { get; init; } = string.Empty;
    [Range(1, int.MaxValue)] public int? Difficulty { get; init; }
    public int[] Rating { get; init; } = [];
    public string[] Tags { get; init; } = [];
    public bool? OnlyTags { get; init; }
    public string? TagMode { get; init; }

    public string ResolveTagMode() => TagMode?.ToLowerInvariant() switch
    {
        "combo" => "combo",
        "any" => "any",
        "only" => "only",
        _ => OnlyTags == false ? "combo" : "only"
    };
    public string Lang { get; init; } = Languages.Ru;
    [Range(0, int.MaxValue)] public int GroupOffset { get; init; }
    [Range(1, 1_000_000)] public int? GroupLimit { get; init; }
    public bool IncludeProblems { get; init; } = true;
}

public record LadderLevel(string Division, int Difficulty);
public record LadderTag(string Name, int Priority);
public record LadderProblem(int ContestId, string Index, string Name, int Rating, int SolvedCount, bool Gym, string Source,
    bool IsSolved = false, string Status = ProblemStatuses.None);
public record LadderGroup(string[] Tags, LadderProblem[] Problems, int ProblemCount, int SolvedCount = 0, int FailedCount = 0);
public record LadderResponse(LadderTag[] AvailableTags, LadderGroup[] Groups, int TotalGroups);
public record LadderStatistic(string Handle, int ContestId, string Index, int Attempts,
    bool Solved, long? FirstAcceptedAt, long LastAttemptAt);

public record LadderParticipantReport(string Division, int? Difficulty, int[] Rating,
    string[] Tags, bool ExactTags, int TotalProblems, LadderParticipantResult[] Participants);
public record LadderParticipantResult(string Handle, string FirstName, string LastName,
    int SolvedCount, LadderSolvedProblem[] SolvedProblems);
public record LadderSolvedProblem(int ContestId, string Index, string Name, int Rating,
    bool Gym, string Source, long FirstAcceptedAt);

public record LadderReportTask(int ContestId, string Index, string Name, int Rating, bool Gym, string Source);
public record LadderReportRow(string Handle, string FirstName, string LastName, int Grade, int Rating, int SolvedCount, int FailedCount,
    int TotalAttempts, string[] Cells, int[] AttemptCounts, ulong?[] SolvedSubmissionIds, ulong?[] FailedSubmissionIds);
public record LadderReportResponse(string Division, int[] Rating, int? Difficulty, string[] Tags,
    bool ExactTags, string Lang, int TotalTasks, LadderTag[] AvailableTags,
    LadderReportTask[] Tasks, LadderReportRow[] Rows);
