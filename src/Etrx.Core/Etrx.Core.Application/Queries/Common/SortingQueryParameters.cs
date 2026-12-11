namespace Etrx.Core.Application.Queries.Common;

public record SortingQueryParameters(
    string SortField,
    bool SortOrder = true);