namespace Etrx.Auth.Application.Dtos.Auth;

public record AuthTokensResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    DateTime RefreshTokenExpiresAt
);
