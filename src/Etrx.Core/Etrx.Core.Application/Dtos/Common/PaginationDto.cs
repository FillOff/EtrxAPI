namespace Etrx.Core.Application.Dtos.Common;

public record PaginationDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 100;
}