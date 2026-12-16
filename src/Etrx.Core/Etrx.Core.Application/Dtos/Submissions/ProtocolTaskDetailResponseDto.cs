namespace Etrx.Core.Application.Dtos.Submissions;

public class ProtocolTaskDetailResponseDto
{
    public string Handle { get; init; } = string.Empty;
    public string Index { get; init; } = string.Empty;
    public int ContestId { get; init; }
    public int? ProblemRating { get; init; }
    public string? ProblemName { get; init; }
    public bool Gym { get; init; }
    public string Source { get; init; } = string.Empty;
}
