using Etrx.Core.Application.Dtos.Users;
using Etrx.Core.Application.Constants;
using FluentValidation;

namespace Etrx.Core.Application.Validators;

public class CreateUserRequestDtoValidator : AbstractValidator<CreateUserRequestDto>
{
    public CreateUserRequestDtoValidator()
    {
        RuleFor(x => x.Handle)
            .NotEmpty().WithMessage("Handle can not be empty")
            .Length(RequestLimits.CodeforcesHandleMinLength, RequestLimits.CodeforcesHandleMaxLength)
            .WithMessage($"Handle must be {RequestLimits.CodeforcesHandleMinLength}-{RequestLimits.CodeforcesHandleMaxLength} characters long")
            .Matches(RequestLimits.CodeforcesHandlePattern)
            .WithMessage("Handle may contain only latin letters, digits, '_', '-' and '.'");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("FirstName can not be empty")
            .MaximumLength(RequestLimits.StudentNameMaxLength)
            .WithMessage($"FirstName must not exceed {RequestLimits.StudentNameMaxLength} characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("LastName can not be empty")
            .MaximumLength(RequestLimits.StudentNameMaxLength)
            .WithMessage($"LastName must not exceed {RequestLimits.StudentNameMaxLength} characters");

        RuleFor(x => x.Organization)
            .NotEmpty().WithMessage("Organization can not be empty");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City can not be empty");

        RuleFor(x => x.Grade)
            .GreaterThanOrEqualTo(0).WithMessage("Grade must be greater than or equal to 0");
    }
}
