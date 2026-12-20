using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Api;

namespace Etrx.Core.Infrastructure.ExternalServices;

public sealed class CodeforcesRatingChangesClient : ICodeforcesRatingChangesClient
{
    private const string Endpoint = "https://codeforces.com/api/contest.ratingChanges";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);
    private static readonly Dictionary<int, (DateTimeOffset ExpiresAt, IReadOnlyDictionary<string, int> Values)> Cache = new();

    private readonly HttpClient _httpClient;

    public CodeforcesRatingChangesClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyDictionary<string, int>> GetRatingChangesAsync(int contestId,
        CancellationToken cancellationToken = default)
    {
        lock (Cache)
        {
            if (Cache.TryGetValue(contestId, out var cached) && cached.ExpiresAt > DateTimeOffset.UtcNow)
            {
                return cached.Values;
            }
        }

        var response = await _httpClient.GetFromJsonAsync<CodeforcesRatingChangesResponse>(
            $"{Endpoint}?contestId={contestId}", cancellationToken);
        if (response?.Status != CodeforcesResponseStatuses.Ok || response.Result is null)
        {
            throw new HttpRequestException("Codeforces did not return rating changes.");
        }

        var values = response.Result
            .Where(change => !string.IsNullOrWhiteSpace(change.Handle))
            .GroupBy(change => change.Handle, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key,
                group => group.Last().NewRating - group.Last().OldRating,
                StringComparer.OrdinalIgnoreCase);

        lock (Cache)
        {
            Cache[contestId] = (DateTimeOffset.UtcNow.Add(CacheDuration), values);
        }

        return values;
    }

    private sealed class CodeforcesRatingChangesResponse
    {
        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("result")]
        public List<CodeforcesRatingChange>? Result { get; set; }
    }

    private sealed class CodeforcesRatingChange
    {
        [JsonPropertyName("handle")]
        public string Handle { get; set; } = string.Empty;

        [JsonPropertyName("oldRating")]
        public int OldRating { get; set; }

        [JsonPropertyName("newRating")]
        public int NewRating { get; set; }
    }
}
