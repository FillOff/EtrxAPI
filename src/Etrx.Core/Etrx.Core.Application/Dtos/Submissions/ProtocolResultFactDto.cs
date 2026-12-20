namespace Etrx.Core.Application.Dtos.Submissions;

public record ProtocolResultFactDto(
    string Handle, string FirstName, string LastName, int UserRating,
    int ContestId, string Index, string ParticipantType,
    string? Division, int? ProblemRating, string? ProblemName = null,
    bool Gym = false, string Source = "");
