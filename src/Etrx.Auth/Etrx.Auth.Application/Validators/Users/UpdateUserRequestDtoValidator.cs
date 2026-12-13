using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Application.Validators.Rules;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Users;

public class UpdateUserRequestDtoValidator : AbstractValidator<UpdateUserRequestDto>
{
    public UpdateUserRequestDtoValidator()
    {
        RuleFor(x => x.Username!)
            .NotEmpty().WithMessage("Username must not be empty.")
            .MaximumLength(AuthLimits.UsernameMaxLength).WithMessage($"Username must not exceed {AuthLimits.UsernameMaxLength} characters.")
            .When(x => x.Username is not null);

        RuleFor(x => x.Email!)
            .ValidEmail()
            .When(x => x.Email is not null);
    }
}
