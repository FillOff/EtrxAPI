namespace Etrx.Auth.Application.Dtos.Users;

public record UpdateUserRequestDto(
    string? Username,
    string? Email
);
