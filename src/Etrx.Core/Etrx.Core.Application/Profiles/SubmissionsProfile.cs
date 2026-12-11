using AutoMapper;
using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Domain.Models.Codeforces;

namespace Etrx.Core.Application.Profiles;

public class SubmissionsProfile : Profile
{
    public SubmissionsProfile()
    {
        CreateMap<Submission, GetUserContestProtocolResponseDto>()
            .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.CreationTimeSeconds));

        CreateMap<CodeforcesSubmission, Submission>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SubmissionId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Index, opt => opt.MapFrom(src => src.Problem.Index))
            .ForMember(dest => dest.ParticipantType, opt => opt.MapFrom(src => src.Author.ParticipantType))
            .ForMember(dest => dest.UserId, opt => opt.Ignore());
    }
}
