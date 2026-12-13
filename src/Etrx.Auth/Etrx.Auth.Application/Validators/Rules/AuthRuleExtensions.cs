using Etrx.Auth.Application.Constants;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Rules;

public static class AuthRuleExtensions
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(AuthLimits.EmailMaxLength).WithMessage($"Email must not exceed {AuthLimits.EmailMaxLength} characters.")
            .EmailAddress().WithMessage("Invalid email format.");

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(AuthLimits.PasswordMinLength).WithMessage($"Password must be at least {AuthLimits.PasswordMinLength} characters long.")
            .MaximumLength(AuthLimits.PasswordMaxLength).WithMessage($"Password must not exceed {AuthLimits.PasswordMaxLength} characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
}
