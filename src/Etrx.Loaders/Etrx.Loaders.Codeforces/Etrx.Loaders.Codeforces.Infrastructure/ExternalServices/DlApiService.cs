using Etrx.Loaders.Codeforces.Application.Exceptions.Api;
using Etrx.Loaders.Codeforces.Application.Interfaces.Api;
using Etrx.Loaders.Codeforces.Domain.Models.Dl;

namespace Etrx.Loaders.Codeforces.Infrastructure.ExternalServices;

public class DlApiService : ApiService, IDlApiService
{
    public DlApiService(HttpClient httpClient) : base(httpClient) { }

    protected override async Task<TResult> HandleRequestAsync<TResult>(string url)
    {
        using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException("DL Service returned an error", response.StatusCode, url);
        }

        return await DeserializeAsync<TResult>(response);
    }

    public async Task<List<DlUser>> GetDlUsersAsync()
    {
        return await HandleRequestAsync<List<DlUser>>("https://dl.gsu.by/codeforces/api/students");
    }
}
