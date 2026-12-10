using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Application.Validators.Rules;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Users;

public class ChangePasswordRequestDtoValidator : AbstractValidator<ChangePasswordRequestDto>
{
    public ChangePasswordRequestDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .MaximumLength(AuthLimits.PasswordMaxLength).WithMessage($"Password must not exceed {AuthLimits.PasswordMaxLength} characters.");

        RuleFor(x => x.NewPassword)
            .StrongPassword()
            .NotEqual(x => x.CurrentPassword).WithMessage("New password must differ from the current one.");
    }
}
