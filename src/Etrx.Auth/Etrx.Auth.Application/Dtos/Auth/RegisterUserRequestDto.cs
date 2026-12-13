namespace Etrx.Auth.Application.Dtos.Auth;

public record RegisterUserRequestDto(
    string Email, 
    string Password
);
