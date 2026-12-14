using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Auth;

public class LoginUserRequestDtoValidator : AbstractValidator<LoginUserRequestDto>
{
    public LoginUserRequestDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(AuthLimits.LoginEmailMaxLength).WithMessage($"Email must not exceed {AuthLimits.LoginEmailMaxLength} characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MaximumLength(AuthLimits.PasswordMaxLength).WithMessage($"Password must not exceed {AuthLimits.PasswordMaxLength} characters.");
    }
}
