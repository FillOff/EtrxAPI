namespace Etrx.Core.Domain.Entities;

public class Problem : Entity
{
    public int ContestId { get; set; }
    public string Index { get; set; } = string.Empty;

    public Guid GuidContestId { get; set; }
    public Contest Contest { get; set; } = null!;
    public List<ProblemTranslation> ProblemTranslations { get; set; } = [];

    public string Type { get; set; } = string.Empty;
    public double Points { get; set; } = 0;
    public int Rating { get; set; } = 0;
    public int SolvedCount { get; set; } = 0;
    public List<Tag> Tags { get; set; } = [];
}