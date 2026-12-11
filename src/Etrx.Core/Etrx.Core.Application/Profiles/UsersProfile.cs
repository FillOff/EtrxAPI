using AutoMapper;
using Etrx.Core.Application.Dtos.Users;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Profiles;

public class UsersProfile : Profile
{
    public UsersProfile()
    {
        CreateMap<User, UsersResponseDto>();
    }
}