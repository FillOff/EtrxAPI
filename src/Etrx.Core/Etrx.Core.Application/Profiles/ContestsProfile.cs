using AutoMapper;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Contests;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Profiles;

public class ContestsProfile : Profile
{
    public ContestsProfile()
    {
        string lang = Languages.Ru;

        CreateMap<Contest, ContestResponseDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src =>
                src.ContestTranslations
                   .Where(ct => ct.LanguageCode == lang)
                   .Select(ct => ct.Name)
                   .FirstOrDefault() ?? "Unnamed Contest"))
            .AfterMap((src, dest, context) =>
            {
                if (context.Items.TryGetValue("lang", out var langObj) && langObj is string langValue)
                {
                    dest.Name = src.ContestTranslations?
                        .FirstOrDefault(ct => ct.LanguageCode == langValue)?.Name ?? "Unnamed Contest";
                }
            });
    }
}
