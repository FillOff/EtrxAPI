namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record ProtocolTagTaskDto(
    int ContestId, string Index, int? ProblemRating, string? ProblemName,
    bool Gym = false, string Source = "");
