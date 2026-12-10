using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Application.Interfaces.Repositories;

public interface IUserExternalLoginRepository : IBaseRepository<UserExternalLogin>
{
    Task<UserExternalLogin?> GetByProviderKeyAsync(string provider, string externalUserId, CancellationToken cancellationToken);
}
