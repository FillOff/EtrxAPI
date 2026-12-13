using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Options;
using Etrx.Auth.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Etrx.Auth.Api.Services;

public class DatabaseInitializer : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AdminOptions _adminOptions;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        IServiceScopeFactory scopeFactory,
        IOptions<AdminOptions> adminOptions,
        ILogger<DatabaseInitializer> logger)
    {
        _scopeFactory = scopeFactory;
        _adminOptions = adminOptions.Value;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();

        await ApplyMigrationsAsync(scope.ServiceProvider, cancellationToken);
        await EnsureAdminAsync(scope.ServiceProvider, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ApplyMigrationsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

        var migrations = dbContext.Database.GetMigrations().ToList();
        if (migrations.Count == 0)
        {
            throw new InvalidOperationException(
                $"No EF Core migrations found in {typeof(ApplicationDbContext).Assembly.GetName().Name}. " +
                "Run 'dotnet ef migrations add InitialCreate' and rebuild the image.");
        }

        var pending = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        if (pending.Count > 0)
        {
            _logger.LogInformation("Applying migrations: {Migrations}", string.Join(", ", pending));
        }

        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    private async Task EnsureAdminAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_adminOptions.Email) || string.IsNullOrWhiteSpace(_adminOptions.Password))
        {
            return;
        }

        var userService = serviceProvider.GetRequiredService<IUserService>();

        var result = await userService.EnsureAdminAsync(_adminOptions.Email, _adminOptions.Password, cancellationToken);
        if (result.IsFailure)
        {
            throw new InvalidOperationException($"Failed to create initial admin: {result.Error.Message}");
        }

        _logger.LogInformation("Initial admin {Email} is ready.", _adminOptions.Email);
    }
}
