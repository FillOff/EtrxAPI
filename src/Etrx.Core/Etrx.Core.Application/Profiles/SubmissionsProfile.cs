using AutoMapper;
using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Profiles;

public class SubmissionsProfile : Profile
{
    public SubmissionsProfile()
    {
        CreateMap<Submission, GetUserContestProtocolResponseDto>()
            .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.CreationTimeSeconds));
    }
}
