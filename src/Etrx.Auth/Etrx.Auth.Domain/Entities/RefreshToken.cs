namespace Etrx.Auth.Domain.Entities;

public class RefreshToken : Entity
{
    public Guid UserId { get; set; }
    public Guid SessionId { get; set; }

    public string TokenHash { get; set; } = null!;

    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }

    public User User { get; set; } = null!;
}
