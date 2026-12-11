using Newtonsoft.Json;

namespace Etrx.Core.Domain.Models.Codeforces;

public class CodeforcesSubmissionMember
{
    [JsonProperty("handle")]
    public string Handle { get; set; } = null!;
}
