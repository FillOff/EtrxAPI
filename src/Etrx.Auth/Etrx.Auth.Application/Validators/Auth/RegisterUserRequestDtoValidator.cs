using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Auth;

public class RegisterUserRequestDtoValidator : AbstractValidator<RegisterUserRequestDto>
{
    public RegisterUserRequestDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(AuthLimits.EmailMaxLength).WithMessage($"Email must not exceed {AuthLimits.EmailMaxLength} characters.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(AuthLimits.PasswordMinLength).WithMessage($"Password must be at least {AuthLimits.PasswordMinLength} characters long.")
            .MaximumLength(AuthLimits.PasswordMaxLength).WithMessage($"Password must not exceed {AuthLimits.PasswordMaxLength} characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
    }
}
