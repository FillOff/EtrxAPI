using Etrx.Auth.Domain.Common.Result;

namespace Etrx.Auth.Application.Interfaces.Services;

public interface IValidationService
{
    Task<Result> ValidateAsync<T>(T request, CancellationToken cancellationToken);
}
