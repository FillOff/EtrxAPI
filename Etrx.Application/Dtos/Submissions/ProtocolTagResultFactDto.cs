namespace Etrx.Application.Dtos.Submissions;

public sealed record ProtocolTagResultFactDto(
    string Handle, string Name, int Rating, string Tag,
    int ContestId, string Index, int? ProblemRating, string? ProblemName);

public sealed record ProtocolTagMatrixRowDto(
    string Handle, string Name, int Rating, string Tag, int Count);

public sealed record ProtocolTagTaskDto(
    int ContestId, string Index, int? ProblemRating, string? ProblemName);
