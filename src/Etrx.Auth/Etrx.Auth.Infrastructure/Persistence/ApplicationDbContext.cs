using Etrx.Auth.Domain.Entities;
using Etrx.Auth.Domain.Enums;
using Etrx.Auth.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Auth.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public const string UserRoleEnumName = "user_role_enum";

    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    { }

    public DbSet<User> Users { get; set; }
    public DbSet<UserExternalLogin> ExternalLogins { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
        modelBuilder.HasPostgresEnum<UserRole>(name: UserRoleEnumName);
    }
}
