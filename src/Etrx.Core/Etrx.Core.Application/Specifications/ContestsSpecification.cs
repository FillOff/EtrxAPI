using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Queries;
using Etrx.Core.Domain.Entities;
using LinqKit;

namespace Etrx.Core.Application.Specifications;

public class ContestsSpecification : BaseSpecification<Contest>
{
    public ContestsSpecification(ContestQueryParameters parameters)
    {
        var predicate = PredicateBuilder.New<Contest>(true);
        predicate = predicate.And(c => c.Phase != ContestPhases.Before);

        if (parameters.ContestId is not null)
        {
            predicate = predicate.And(c => c.ContestId.ToString().StartsWith(parameters.ContestId));
        }

        if (parameters.Gym is not null)
        {
            predicate = predicate.And(c => c.Gym == parameters.Gym);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Source))
        {
            predicate = predicate.And(c => c.Source == parameters.Source);
        }

        FilterCondition = predicate;

        bool isAscending = parameters.Sorting.SortOrder == true;

        switch (parameters.Sorting.SortField.ToLowerInvariant())
        {
            case "name":
                if (isAscending) OrderBy = c => c.ContestTranslations.FirstOrDefault(t => t.LanguageCode == parameters.Lang)!.Name;
                else OrderByDescending = c => c.ContestTranslations.FirstOrDefault(t => t.LanguageCode == parameters.Lang)!.Name;
                break;

            case "starttime":
                if (isAscending) OrderBy = c => c.StartTime;
                else OrderByDescending = c => c.StartTime;
                break;

            case "durationseconds":
                if (isAscending) OrderBy = c => c.DurationSeconds;
                else OrderByDescending = c => c.DurationSeconds;
                break;

            case "relativetimeseconds":
                if (isAscending) OrderBy = c => c.RelativeTimeSeconds;
                else OrderByDescending = c => c.RelativeTimeSeconds;
                break;

            case "gym":
                if (isAscending) OrderBy = c => c.Gym;
                else OrderByDescending = c => c.Gym;
                break;

            case "iscontestloaded":
                if (isAscending) OrderBy = c => c.IsContestLoaded;
                else OrderByDescending = c => c.IsContestLoaded;
                break;

            case "contestid":
            default:
                if (isAscending) OrderBy = c => c.ContestId;
                else OrderByDescending = c => c.ContestId;
                break;
        }
    }
}
