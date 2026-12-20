namespace Etrx.Core.Application.Dtos.Submissions;

public record ProtocolStandingsTaskDto(int ContestId, string Index, string? ProblemName);

public record ProtocolStandingsCellDto(string Value, string Status, int Attempts);

public record ProtocolStandingsRowDto(
    int Place, string Handle, string Name, int Rating, int Grade,
    int SolvedCount, int TotalAttempts, IReadOnlyList<ProtocolStandingsCellDto> Results);

public record ProtocolStandingsResponseDto(
    IReadOnlyList<ProtocolStandingsTaskDto> Tasks,
    IReadOnlyList<ProtocolStandingsRowDto> Rows);

public record ProtocolStandingsFactDto(
    string Handle, string FirstName, string LastName, int Rating, int Grade,
    int ContestId, string Index, string? ProblemName, long CreationTimeSeconds,
    ulong SubmissionId, string? Verdict, string ParticipantType, string? Division);
