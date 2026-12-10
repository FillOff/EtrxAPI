using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Validators.Rules;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Auth;

public class RegisterUserRequestDtoValidator : AbstractValidator<RegisterUserRequestDto>
{
    public RegisterUserRequestDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
    }
}
