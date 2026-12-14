using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Application.Interfaces.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetWithExternalLoginsAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<User>> GetAllOrderedByNameAsync(CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
}
