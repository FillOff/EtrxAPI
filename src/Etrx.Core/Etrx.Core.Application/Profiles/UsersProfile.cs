using AutoMapper;
using Etrx.Core.Application.Dtos.Users;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Domain.Models.Codeforces;
using Etrx.Core.Domain.Models.Dl;

namespace Etrx.Core.Application.Profiles;

public class UsersProfile : Profile
{
    public UsersProfile()
    {
        CreateMap<User, UsersResponseDto>();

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