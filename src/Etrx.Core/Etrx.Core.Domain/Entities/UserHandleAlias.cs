namespace Etrx.Core.Domain.Entities;

// Lowercase historical Codeforces handle, tied to the immutable Core user ID.
public sealed class UserHandleAlias
{
    public string Handle { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
