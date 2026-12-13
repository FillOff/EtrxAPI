namespace Etrx.Loaders.Codeforces.Domain.Models.Codeforces;

public class CodeforcesProblemResult
{
    public double Points { get; set; }
    public int? Penalty { get; set; }
    public int RejectedAttemptCount { get; set; }
    public string Type { get; set; } = string.Empty;
    public long? BestSubmissionTimeSeconds { get; set; }
}
