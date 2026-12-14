namespace Etrx.Auth.Application.Interfaces.Api;

public interface ICoreApiService
{
    Task<string?> LinkDlStudentAsync(Guid userId, long dlId, string? firstName, string? lastName, CancellationToken cancellationToken);
}
