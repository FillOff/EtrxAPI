using Etrx.Core.Application.Dtos.Tags;

namespace Etrx.Core.Application.Interfaces.Services;

public interface ITagService
{
    Task<IList<TagsResponseDto>> GetTagsAsync();
    Task UpdateTagsAsync(UpdateTagsRequestDto dto);
}