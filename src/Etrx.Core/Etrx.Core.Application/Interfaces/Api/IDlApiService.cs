using Etrx.Core.Domain.Models.Dl;

namespace Etrx.Core.Application.Interfaces.Api;

public interface IDlApiService
{
    Task<List<DlUser>> GetDlUsersAsync();
}
