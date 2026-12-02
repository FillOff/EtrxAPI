namespace Etrx.Auth.Domain.Interfaces.Common;

public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; set; }
}
