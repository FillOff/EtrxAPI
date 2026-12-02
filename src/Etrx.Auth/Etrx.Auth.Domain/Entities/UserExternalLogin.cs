using Etrx.Auth.Domain.Interfaces.Common;

namespace Etrx.Auth.Domain.Entities;

public class UserExternalLogin: Entity, ISoftDeletable
{
    public Guid UserId { get; set; }

    public string Provider { get; set; } = null!;
    public string ExternalUserId { get; set; } = null!;
    public string? ExternalUsername { get; set; }

    public DateTimeOffset LinkedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }

    public User User { get; set; } = null!;
}
