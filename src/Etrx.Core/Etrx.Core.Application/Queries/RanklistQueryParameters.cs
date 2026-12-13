using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Queries.Common;

namespace Etrx.Core.Application.Queries;

public record RanklistQueryParameters(
    SortingQueryParameters Sorting,
    int ContestId,
    string ParticipantType = ParticipantTypes.All,
    string Lang = Languages.Ru);