using AutoMapper;
using Etrx.Core.Domain.Entities;
using Etrx.Loaders.Codeforces.Domain.Models.Codeforces;
using Etrx.Loaders.Codeforces.Domain.Models.Dl;

namespace Etrx.Loaders.Codeforces.Application.Profiles;

public class CodeforcesProfile : Profile
{
    public CodeforcesProfile()
    {
        CreateMap<CodeforcesContest, Contest>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Gym, opt => opt.Ignore())
            .ForMember(dest => dest.IsContestLoaded, opt => opt.Ignore())
            .ForMember(dest => dest.SyncAttempts, opt => opt.Ignore())
            .ForMember(dest => dest.ContestTranslations, opt => opt.Ignore());

        CreateMap<CodeforcesContest, ContestTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ContestId, opt => opt.Ignore())
            .ForMember(dest => dest.LanguageCode, opt => opt.Ignore());

        CreateMap<CodeforcesProblem, Problem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SolvedCount, opt => opt.Ignore())
            .ForMember(dest => dest.ProblemTranslations, opt => opt.Ignore())
            .ForMember(dest => dest.GuidContestId, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        CreateMap<CodeforcesProblem, ProblemTranslation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ProblemId, opt => opt.Ignore())
            .ForMember(dest => dest.LanguageCode, opt => opt.Ignore());

        CreateMap<CodeforcesSubmission, Submission>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SubmissionId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Index, opt => opt.MapFrom(src => src.Problem.Index))
            .ForMember(dest => dest.ParticipantType, opt => opt.MapFrom(src => src.Author.ParticipantType))
            .ForMember(dest => dest.UserId, opt => opt.Ignore());

        CreateMap<CodeforcesRanklistRow, RanklistRow>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ContestId, opt => opt.Ignore())
            .ForMember(dest => dest.Handle, opt => opt.MapFrom(src => src.Party.Members[0].Handle))
            .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => src.Party.ParticipantId > 0 ? (int?)src.Party.ParticipantId : null))
            .ForMember(dest => dest.TeamName, opt => opt.MapFrom(src => src.Party.TeamName))
            .ForMember(dest => dest.MemberHandles, opt => opt.MapFrom(src => src.Party.Members.Select(member => member.Handle)))
            .ForMember(dest => dest.ParticipantType, opt => opt.MapFrom(src => src.Party.ParticipantType))
            .ForMember(dest => dest.ProblemResults, opt => opt.Ignore());

        CreateMap<CodeforcesProblemResult, ProblemResult>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RanklistRowId, opt => opt.Ignore())
            .ForMember(dest => dest.Index, opt => opt.Ignore());

        CreateMap<CodeforcesUser, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.FirstName, opt => opt.Ignore())
            .ForMember(dest => dest.LastName, opt => opt.Ignore())
            .ForMember(dest => dest.Grade, opt => opt.Ignore())
            .ForMember(dest => dest.Organization, opt => opt.Ignore())
            .ForMember(dest => dest.City, opt => opt.Ignore());

        CreateMap<DlUser, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Handle, opt => opt.Ignore());
    }
}
