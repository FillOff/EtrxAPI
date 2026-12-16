namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record ProtocolTagResultFactDto(
    string Handle, string Name, int Rating, string Tag,
    int ContestId, string Index, int? ProblemRating, string? ProblemName,
    bool Gym = false, string Source = "");
