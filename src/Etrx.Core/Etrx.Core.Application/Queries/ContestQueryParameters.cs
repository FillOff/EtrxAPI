using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Queries.Common;

namespace Etrx.Core.Application.Queries;

public record ContestQueryParameters(
    PaginationQueryParameters Pagination,
    SortingQueryParameters Sorting,
    string? ContestId = null,
    bool? Gym = null,
    string? Source = null,
    string Lang = Languages.Ru);