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
            .Length(RequestLimits.CodeforcesHandleMinLength, RequestLimits.CodeforcesHandleMaxLength)
            .WithMessage($"Handle must be {RequestLimits.CodeforcesHandleMinLength}-{RequestLimits.CodeforcesHandleMaxLength} characters long")
            .Matches(RequestLimits.CodeforcesHandlePattern).WithMessage("Handle may contain only latin letters, digits, '_', '-' and '.'");
    }
}
