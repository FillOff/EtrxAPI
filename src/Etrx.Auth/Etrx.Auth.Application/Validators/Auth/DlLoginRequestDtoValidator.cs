using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Auth;
using FluentValidation;

namespace Etrx.Auth.Application.Validators.Auth;

public class DlLoginRequestDtoValidator : AbstractValidator<DlLoginRequestDto>
{
    public DlLoginRequestDtoValidator()
    {
        RuleFor(x => x.SessionId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Session id is required.")
            .MaximumLength(AuthLimits.ExternalSessionIdMaxLength).WithMessage("Session id is invalid.")
            .Must(x => Guid.TryParse(Uri.UnescapeDataString(x.Trim()), out _)).WithMessage("Session id is invalid.");
    }
}
