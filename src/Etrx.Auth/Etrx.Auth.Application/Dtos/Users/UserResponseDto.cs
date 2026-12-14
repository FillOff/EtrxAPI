namespace Etrx.Auth.Application.Dtos.Users;

public record UserResponseDto(
    Guid Id,
    string? Username,
    string? Email,
    string? FirstName,
    string? LastName,
    string? DlId,
    string Role,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
