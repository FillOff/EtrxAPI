using AutoMapper;
using Etrx.Core.Application.Dtos.Tags;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Profiles;

public class TagProfile : Profile
{
    public TagProfile()
    {
        CreateMap<Tag, TagsResponseDto>();
    }
}
