namespace Etrx.Core.Domain.Entities;

public class UserPageFilters
{
    public Guid UserId { get; set; }
    public string Page { get; set; } = string.Empty;
    public string FiltersJson { get; set; } = "{}";
    public DateTimeOffset UpdatedAt { get; set; }
}
