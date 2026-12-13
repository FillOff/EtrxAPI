using Newtonsoft.Json;

namespace Etrx.Loaders.Codeforces.Domain.Models.Codeforces;

public class CodeforcesSubmissionMember
{
    [JsonProperty("handle")]
    public string Handle { get; set; } = null!;
}
