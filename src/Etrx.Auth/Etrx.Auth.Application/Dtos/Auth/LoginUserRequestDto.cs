namespace Etrx.Auth.Application.Dtos.Auth;

public record LoginUserRequestDto(
    string Email,
    string Password
);
