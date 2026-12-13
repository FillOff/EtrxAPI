using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Auth;

public class RefreshTokenRequestDtoValidator : AbstractValidator<RefreshTokenRequestDto>
{
    public RefreshTokenRequestDtoValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required.")
            .MaximumLength(AuthLimits.RefreshTokenMaxLength).WithMessage("Refresh token is invalid.");
    }
}
