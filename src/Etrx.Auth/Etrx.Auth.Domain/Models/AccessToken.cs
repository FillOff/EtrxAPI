namespace Etrx.Auth.Domain.Models;

public record AccessToken(
    string Token,
    DateTimeOffset ExpiresAt
);
