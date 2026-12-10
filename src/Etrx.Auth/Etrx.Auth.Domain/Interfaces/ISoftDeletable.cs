namespace Etrx.Auth.Domain.Interfaces;

public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; set; }
}
