using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Common;

namespace Etrx.Core.Application.Dtos.Problems;

public record GetSortProblemRequestDto
{
    public PaginationDto Pagination { get; set; } = new PaginationDto();
    public SortingDto Sorting { get; set; } = new SortingDto() { SortField = "contestid", SortOrder = SortOrders.Asc };
    public ProblemFiltersDto Filters { get; set; } = new ProblemFiltersDto();
    public string? ProblemName { get; set; }
    public bool IsOnly { get; set; } = false;
    public string Lang { get; set; } = Languages.Ru;
    public string[] Statuses { get; set; } = [];
    public bool HideSolved { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public Guid? CurrentUserId { get; set; }
}
