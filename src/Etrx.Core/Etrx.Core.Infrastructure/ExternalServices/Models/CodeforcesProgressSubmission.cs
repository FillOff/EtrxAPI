using System.Text.Json.Serialization;

namespace Etrx.Core.Infrastructure.ExternalServices.Models;

public sealed class CodeforcesProgressSubmission
{
    [JsonPropertyName("verdict")]
    public string? Verdict { get; set; }
    [JsonPropertyName("problem")]
    public CodeforcesProgressProblem? Problem { get; set; }
}
