using System.Net.Http.Json;
using System.Text.Json;
using Etrx.Auth.Application.Interfaces.Api;
using Microsoft.Extensions.Logging;

namespace Etrx.Auth.Infrastructure.ExternalServices;

public class CoreApiService : ICoreApiService
{
    private const string LinkDlStudentPath = "internal/students/dl-link";

    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly ILogger<CoreApiService> _logger;

    public CoreApiService(HttpClient httpClient, ILogger<CoreApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string?> LinkDlStudentAsync(
        Guid userId,
        long dlId,
        string? firstName,
        string? lastName,
        CancellationToken cancellationToken)
    {
        if (_httpClient.BaseAddress is null)
        {
            return null;
        }

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                LinkDlStudentPath,
                new { userId, dlId, firstName, lastName },
                s_jsonOptions,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Core returned {StatusCode} while linking DL user {DlId}.", (int)response.StatusCode, dlId);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<LinkDlStudentResponse>(s_jsonOptions, cancellationToken);
            return result?.Handle;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
            or TaskCanceledException { InnerException: TimeoutException })
        {
            _logger.LogWarning(exception, "Core is unavailable while linking DL user {DlId}.", dlId);
            return null;
        }
    }

    private sealed record LinkDlStudentResponse(string? Handle);
}
