namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record ProtocolTaskSubmissionDto(
    ulong SubmissionId,
    int ContestId,
    string Index,
    string? ProblemName,
    bool Gym,
    string Source,
    long Time,
    string ParticipantType,
    string ProgrammingLanguage,
    string? Verdict);
