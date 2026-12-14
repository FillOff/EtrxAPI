using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Application.Validators.Rules;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Users;

public class AdminCredentialsDtoValidator : AbstractValidator<AdminCredentialsDto>
{
    public AdminCredentialsDtoValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
    }
}
