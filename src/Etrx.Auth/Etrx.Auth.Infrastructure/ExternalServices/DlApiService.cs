using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Etrx.Auth.Application.Interfaces.Api;
using Etrx.Auth.Domain.Common.Result;
using Etrx.Auth.Domain.Models.Dl;

namespace Etrx.Auth.Infrastructure.ExternalServices;

public class DlApiService : IDlApiService
{
    private const string GetUserInfoPath = "restapi/get-user-info";
    private const string GetUserDetailsPath = "restapi/get-id-user-info";

    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public DlApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<Result<DlUserInfo>> GetUserInfoAsync(string sessionId, CancellationToken cancellationToken) =>
        SendAsync<DlUserInfo>(
            () => _httpClient.PostAsJsonAsync(GetUserInfoPath, new { sessionId }, s_jsonOptions, cancellationToken),
            cancellationToken);

    public Task<Result<DlUserDetails>> GetUserDetailsAsync(long userId, CancellationToken cancellationToken) =>
        SendAsync<DlUserDetails>(
            () => _httpClient.GetAsync($"{GetUserDetailsPath}?userId={userId}", cancellationToken),
            cancellationToken);

    private static async Task<Result<T>> SendAsync<T>(
        Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await send();

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
            {
                return Error.Unauthorized("External session is invalid or expired.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return Error.Failure($"External auth service returned {(int)response.StatusCode}.");
            }

            var result = await response.Content.ReadFromJsonAsync<T>(s_jsonOptions, cancellationToken);

            return result is null
                ? Error.Failure("External auth service returned an empty response.")
                : Result<T>.Success(result);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException
            or TaskCanceledException { InnerException: TimeoutException })
        {
            return Error.Failure("External auth service is unavailable.");
        }
    }
}
