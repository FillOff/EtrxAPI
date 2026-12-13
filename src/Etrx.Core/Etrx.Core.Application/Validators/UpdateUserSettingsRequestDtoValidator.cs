using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Settings;
using FluentValidation;

namespace Etrx.Core.Application.Validators;

public class UpdateUserSettingsRequestDtoValidator : AbstractValidator<UpdateUserSettingsRequestDto>
{
    public UpdateUserSettingsRequestDtoValidator()
    {
        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("Language can not be empty")
            .Must(UserSettingsValues.Languages.Contains)
            .WithMessage($"Language must be one of: {string.Join(", ", UserSettingsValues.Languages)}");

        RuleFor(x => x.Theme)
            .NotEmpty().WithMessage("Theme can not be empty")
            .Must(UserSettingsValues.Themes.Contains)
            .WithMessage($"Theme must be one of: {string.Join(", ", UserSettingsValues.Themes)}");
    }
}
