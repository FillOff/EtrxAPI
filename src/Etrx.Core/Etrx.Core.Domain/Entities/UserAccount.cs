namespace Etrx.Core.Domain.Entities;

public class UserAccount
{
    public Guid UserId { get; set; }
    public string Source { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public DateTimeOffset LinkedAt { get; set; }
}
