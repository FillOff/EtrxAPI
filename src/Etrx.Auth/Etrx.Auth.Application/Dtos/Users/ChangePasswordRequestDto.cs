namespace Etrx.Auth.Application.Dtos.Users;

public record ChangePasswordRequestDto(
    string? CurrentPassword,
    string NewPassword
);
