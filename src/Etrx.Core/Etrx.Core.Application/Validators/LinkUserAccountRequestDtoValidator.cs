using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Settings;
using FluentValidation;

namespace Etrx.Core.Application.Validators;

public class LinkUserAccountRequestDtoValidator : AbstractValidator<LinkUserAccountRequestDto>
{
    public LinkUserAccountRequestDtoValidator()
    {
        RuleFor(x => x.Handle)
            .NotEmpty().WithMessage("Handle can not be empty")
            .MaximumLength(RequestLimits.MaxHandleLength)
            .WithMessage($"Handle must not exceed {RequestLimits.MaxHandleLength} characters")
            .Matches("^[A-Za-z0-9_.-]+$").WithMessage("Handle may contain only latin letters, digits, '_', '-' and '.'");
    }
}
