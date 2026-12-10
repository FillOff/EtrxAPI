using Etrx.Auth.Domain.Common.Result;
using Etrx.Auth.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Auth.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this Result<T> result,
        ControllerBase controller,
        int successStatusCode = StatusCodes.Status200OK) =>
        result.IsSuccess ? controller.StatusCode(successStatusCode, result.Value) : result.Error.ToProblem(controller);

    public static IActionResult ToActionResult(this Result result, ControllerBase controller) =>
        result.IsSuccess ? controller.NoContent() : result.Error.ToProblem(controller);

    private static IActionResult ToProblem(this Error error, ControllerBase controller)
    {
        if (error.Type == ErrorType.Validation && error.ValidationErrors is not null)
        {
            var details = new ValidationProblemDetails(error.ValidationErrors.ToDictionary(x => x.Key, x => x.Value))
            {
                Title = error.Message,
                Status = StatusCodes.Status400BadRequest
            };

            return controller.BadRequest(details);
        }

        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.Problem(title: error.Message, statusCode: statusCode);
    }
}
