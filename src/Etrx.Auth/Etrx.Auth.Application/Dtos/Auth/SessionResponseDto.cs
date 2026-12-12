namespace Etrx.Auth.Application.Dtos.Auth;

public record SessionResponseDto(
    Guid SessionId,
    string? UserAgent,
    string? IpAddress,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    bool Current
);
