using Etrx.Loaders.Codeforces.Domain.Models.Dl;

namespace Etrx.Loaders.Codeforces.Application.Interfaces.Api;

public interface IDlApiService
{
    Task<List<DlUser>> GetDlUsersAsync();
}
