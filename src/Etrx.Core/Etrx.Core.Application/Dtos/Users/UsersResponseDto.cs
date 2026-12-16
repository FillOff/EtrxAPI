namespace Etrx.Core.Application.Dtos.Users;

public record class UsersResponseDto(
    string Handle,
    long? DlId,
    string? FirstName,
    string? LastName,
    string? Organization,
    string? City,
    int? Grade,
    int Rating);
