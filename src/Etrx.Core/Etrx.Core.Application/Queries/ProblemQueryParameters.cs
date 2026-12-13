using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Domain.Enums;

namespace Etrx.Core.Application.Queries;

public record ProblemQueryParameters(
    PaginationQueryParameters Pagination,
    SortingQueryParameters Sorting,
    string? Tags = null,
    string? Indexes = null,
    string? ProblemName = null,
    List<RankEnum>? Ranks = null,
    List<string>? Divisions = null,
    int MinRating = 0,
    int MaxRating = 10000,
    double MinPoints = 0,
    double MaxPoints = 10000,
    double MinSolved = 0,
    double MaxSolved = 10000,
    int MinDifficulty = 0,
    int MaxDifficulty = 10000,
    bool IsOnly = false,
    string Lang = Languages.Ru);