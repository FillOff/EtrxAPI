using Etrx.Auth.Domain.Common.Result;
using Etrx.Auth.Domain.Models.Dl;

namespace Etrx.Auth.Application.Interfaces.Api;

public interface IDlApiService
{
    Task<Result<DlUserInfo>> GetUserInfoAsync(string sessionId, CancellationToken cancellationToken);
    Task<Result<DlUserDetails>> GetUserDetailsAsync(long userId, CancellationToken cancellationToken);
}
