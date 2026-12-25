using System.Net;
using System.Net.Http.Json;
using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Api;

namespace Etrx.Core.Infrastructure.ExternalServices;

public sealed class CodeforcesSourceClient(HttpClient httpClient) : ICodeforcesSourceClient
{
    public async Task<CodeforcesSourceResponseDto?> GetSourceAsync(
        int contestId,
        ulong submissionId,
        bool gym,
        string? source,
        CancellationToken cancellationToken = default)
    {
        var url = $"source?contestId={contestId}&submissionId={submissionId}&gym={(gym ? "true" : "false")}" +
                  $"&source={Uri.EscapeDataString(source ?? string.Empty)}";

        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.BadRequest)
                return null;
            if (!response.IsSuccessStatusCode)
                throw new ServiceUnavailableException("Solution source service is temporarily unavailable.");

            var result = await response.Content.ReadFromJsonAsync<CodeforcesSourceResponseDto>(cancellationToken);
            return string.IsNullOrWhiteSpace(result?.Source) ? null : result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            throw new ServiceUnavailableException("Could not reach the solution source service.");
        }
    }
}
