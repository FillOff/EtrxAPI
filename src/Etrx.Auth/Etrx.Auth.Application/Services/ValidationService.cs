using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Domain.Common.Result;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Etrx.Auth.Application.Services;

public class ValidationService(IServiceProvider serviceProvider) : IValidationService
{
    public async Task<Result> ValidateAsync<T>(T request, CancellationToken cancellationToken)
    {
        var validator = serviceProvider.GetService<IValidator<T>>();
        if (validator is null)
            return Result.Success();

        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (validationResult.IsValid)
            return Result.Success();

        var errors = validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        return Error.Validation("One or more validation errors occurred.", errors);
    }
}
