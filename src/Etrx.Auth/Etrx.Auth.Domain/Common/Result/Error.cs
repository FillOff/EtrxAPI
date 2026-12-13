using Etrx.Auth.Domain.Enums;

namespace Etrx.Auth.Domain.Common.Result;

public sealed class Error
{
    public string Message { get; set; } = string.Empty;
    public ErrorType Type { get; set; }
    public IReadOnlyDictionary<string, string[]>? ValidationErrors = null;

    public Error(
        string message, 
        ErrorType type, 
        IReadOnlyDictionary<string, string[]>? validationError = null)
    {
        Message = message;
        Type = type;
        ValidationErrors = validationError;
    }

    public static readonly Error None = new(string.Empty, ErrorType.None);

    public static Error Validation(string message, IReadOnlyDictionary<string, string[]>? errors = null) =>
        new(message, ErrorType.Validation, errors);

    public static Error Unauthorized(string message) =>
        new(message, ErrorType.Unauthorized);

    public static Error Forbidden(string message) =>
        new(message, ErrorType.Forbidden);

    public static Error NotFound(string message) =>
        new(message, ErrorType.NotFound);

    public static Error Conflict(string message) =>
        new(message, ErrorType.Conflict);

    public static Error Failure(string message) =>
        new(message, ErrorType.Failure);
}
