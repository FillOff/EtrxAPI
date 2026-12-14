namespace Etrx.Core.Application.Dtos.Users;

public record LinkDlStudentRequestDto(
    Guid UserId,
    long DlId,
    string? FirstName,
    string? LastName);
