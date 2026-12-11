using Newtonsoft.Json;

namespace Etrx.Core.Domain.Models.Codeforces;

public class CodeforcesProblemSetResult
{
    [JsonProperty("problems")]
    public List<CodeforcesProblem> Problems { get; set; } = [];

    [JsonProperty("problemStatistics")]
    public List<CodeforcesProblemStatistics> ProblemStatistics { get; set; } = [];
}
