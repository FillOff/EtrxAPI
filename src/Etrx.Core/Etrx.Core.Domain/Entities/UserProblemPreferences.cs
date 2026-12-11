namespace Etrx.Core.Domain.Entities;

public class UserProblemPreferences
{
    public Guid UserId { get; set; }
    public string LadderFiltersJson { get; set; } = "{}";
    public string FiltersJson { get; set; } = "{}";
}
