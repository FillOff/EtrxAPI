namespace Etrx.Core.Domain.Entities;

public class ContestTranslation : Entity
{
    public Guid ContestId { get; set; }
    public string LanguageCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
