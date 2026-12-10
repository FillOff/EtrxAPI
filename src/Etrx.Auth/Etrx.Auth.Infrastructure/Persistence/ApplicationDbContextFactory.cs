using Etrx.Auth.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Etrx.Auth.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private const string ConnectionStringVariable = "ConnectionStrings__AuthDatabase";
    private const string FallbackConnectionString = "Host=localhost;Port=5432;Database=etrx_auth;Username=etrx_auth;Password=etrx_auth";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? FallbackConnectionString;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MapEnum<UserRole>(ApplicationDbContext.UserRoleEnumName))
            .Options;

        return new ApplicationDbContext(options);
    }
}
