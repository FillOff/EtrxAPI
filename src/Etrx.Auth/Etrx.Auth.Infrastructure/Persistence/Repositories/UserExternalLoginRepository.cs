using Etrx.Auth.Application.Interfaces.Repositories;
using Etrx.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Auth.Infrastructure.Persistence.Repositories;

public class UserExternalLoginRepository : BaseRepository<UserExternalLogin>, IUserExternalLoginRepository
{
    public UserExternalLoginRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    { }

    public async Task<UserExternalLogin?> GetByProviderKeyAsync(
        string provider,
        string externalUserId,
        CancellationToken cancellationToken)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.User.DeletedAt == null)
            .FirstOrDefaultAsync(x => x.Provider == provider && x.ExternalUserId == externalUserId, cancellationToken);
    }
}
