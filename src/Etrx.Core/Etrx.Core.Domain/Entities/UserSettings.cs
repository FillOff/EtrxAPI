namespace Etrx.Core.Domain.Entities;

public class UserSettings
{
    public Guid UserId { get; set; }
    public string Language { get; set; } = string.Empty;
    public string Theme { get; set; } = string.Empty;
    public string CollapsedFilterPanels { get; set; } = string.Empty;
    public DateTimeOffset UpdatedAt { get; set; }
}
