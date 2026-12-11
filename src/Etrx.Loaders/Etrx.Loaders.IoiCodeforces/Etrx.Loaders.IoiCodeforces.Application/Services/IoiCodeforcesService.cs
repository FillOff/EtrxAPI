using System.Globalization;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Domain.Entities;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;
using Etrx.Loaders.IoiCodeforces.Domain.Models.IoiCodeforces;

namespace Etrx.Loaders.IoiCodeforces.Application.Services;

public class IoiCodeforcesService : IIoiCodeforcesService
{
    private readonly IUnitOfWork _unitOfWork;

    public IoiCodeforcesService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task PostContestsAsync(List<IoiCodeforcesContest> contests, string languageCode)
    {
        var contestIds = contests
            .Select(contest => ParseContestId(contest.Id))
            .ToList();
        var existingContests = await _unitOfWork.Contests.GetByContestIdsAsync(contestIds);
        var existingById = existingContests.ToDictionary(contest => contest.ContestId);
        var existingTranslations = await _unitOfWork.ContestTranslations
            .GetByContestIdsAndLanguageAsync(existingContests.Select(contest => contest.Id).ToList(), languageCode);
        var translationsByContestId = existingTranslations.ToDictionary(translation => translation.ContestId);

        var contestsToUpsert = new List<Contest>();
        var translationsToUpsert = new List<ContestTranslation>();

        foreach (var incomingContest in contests)
        {
            var contestId = ParseContestId(incomingContest.Id);
            if (!existingById.TryGetValue(contestId, out var contestEntity))
            {
                contestEntity = new Contest
                {
                    Id = Guid.NewGuid(),
                    ContestId = contestId,
                    Gym = true,
                    IsContestLoaded = false
                };
            }

            contestEntity.ContestId = contestId;
            contestEntity.Type = Sources.Ioi;
            contestEntity.Phase = ContestPhases.Finished;
            contestEntity.Gym = true;
            contestEntity.Source = Sources.Ioi;
            contestEntity.DurationSeconds = ParseDuration(incomingContest.Duration);
            contestEntity.StartTime = ParseStartTime(incomingContest.StartTime);
            contestsToUpsert.Add(contestEntity);

            if (!translationsByContestId.TryGetValue(contestEntity.Id, out var translation))
            {
                translation = new ContestTranslation
                {
                    Id = Guid.NewGuid(),
                    ContestId = contestEntity.Id,
                    LanguageCode = languageCode
                };
            }

            translation.Name = incomingContest.Name;
            translationsToUpsert.Add(translation);
        }

        await _unitOfWork.Contests.InsertOrUpdateAsync(contestsToUpsert);
        await _unitOfWork.ContestTranslations.InsertOrUpdateAsync(translationsToUpsert);
    }

    public async Task PostRanklistRowsAsync(int contestId, IoiCodeforcesStandings standings)
    {
        var contest = await _unitOfWork.Contests.GetByContestIdAsync(contestId)
            ?? throw new Exception($"Contest {contestId} not found");
        var existingRows = await _unitOfWork.RanklistRows.GetByContestIdAsync(contestId);
        var rowsByHandle = existingRows
            .GroupBy(row => row.Handle, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
        var existingResults = await _unitOfWork.ProblemResults
            .GetByRanklistRowIdsAsync(existingRows.Select(row => row.Id).ToList());
        var resultsByRow = existingResults
            .GroupBy(result => result.RanklistRowId)
            .ToDictionary(group => group.Key, group => group.ToDictionary(result => result.Index));

        var rowsToUpsert = new List<RanklistRow>();
        var resultsToUpsert = new List<ProblemResult>();
        var problemIndexes = standings.Rows
            .SelectMany(row => row.ProblemScores)
            .Where(result => !string.IsNullOrWhiteSpace(result.Index))
            .GroupBy(result => result.Index)
            .Select(group => group.First())
            .ToList();
        var existingProblems = await _unitOfWork.Problems.GetByContestAndIndexAsync(
            problemIndexes.Select(result => (contestId, result.Index)).ToList());
        var existingProblemsByIndex = existingProblems.ToDictionary(problem => problem.Index);
        var existingTranslations = await _unitOfWork.ProblemTranslations.GetByProblemIdsAndLanguageAsync(
            existingProblems.Select(problem => problem.Id).ToList(), Languages.Ru);
        var existingEnglishTranslations = await _unitOfWork.ProblemTranslations.GetByProblemIdsAndLanguageAsync(
            existingProblems.Select(problem => problem.Id).ToList(), Languages.En);
        var translationsByProblemAndLanguage = existingTranslations
            .Concat(existingEnglishTranslations)
            .ToDictionary(translation => (translation.ProblemId, translation.LanguageCode));

        foreach (var incomingRow in standings.Rows
            .Where(row => !string.IsNullOrWhiteSpace(row.Handle))
            .GroupBy(row => row.Handle, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First()))
        {
            if (!rowsByHandle.TryGetValue(incomingRow.Handle, out var rowEntity))
            {
                rowEntity = new RanklistRow { Id = Guid.NewGuid(), ContestId = contestId, Handle = incomingRow.Handle };
                rowsByHandle[incomingRow.Handle] = rowEntity;
            }

            rowEntity.Rank = ParseInt(incomingRow.Rank);
            rowEntity.Points = incomingRow.TotalScore;
            rowEntity.ParticipantType = ParticipantTypes.Practice;
            if (!rowsToUpsert.Any(row => row.Id == rowEntity.Id))
            {
                rowsToUpsert.Add(rowEntity);
            }

            resultsByRow.TryGetValue(rowEntity.Id, out var rowResults);
            foreach (var incomingResult in incomingRow.ProblemScores
                .Where(result => !string.IsNullOrWhiteSpace(result.Index))
                .GroupBy(result => result.Index, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First()))
            {
                if (rowResults is null || !rowResults.TryGetValue(incomingResult.Index, out var resultEntity))
                {
                    resultEntity = new ProblemResult
                    {
                        Id = Guid.NewGuid(),
                        RanklistRowId = rowEntity.Id,
                        Index = incomingResult.Index
                    };
                }

                resultEntity.Points = incomingResult.Points;
                resultsToUpsert.Add(resultEntity);
            }
        }

        var problemsToUpsert = new List<Problem>();
        var problemTranslationsToUpsert = new List<ProblemTranslation>();
        foreach (var incomingProblem in problemIndexes)
        {
            if (!existingProblemsByIndex.TryGetValue(incomingProblem.Index, out var problemEntity))
            {
                problemEntity = new Problem
                {
                    Id = Guid.NewGuid(),
                    ContestId = contestId,
                    GuidContestId = contest.Id,
                    Index = incomingProblem.Index,
                    Type = ProblemTypes.Programming
                };
            }

            problemEntity.ContestId = contestId;
            problemEntity.GuidContestId = contest.Id;
            problemEntity.Points = incomingProblem.Points;
            problemsToUpsert.Add(problemEntity);

            foreach (var languageCode in new[] { Languages.Ru, Languages.En })
            {
                if (!translationsByProblemAndLanguage.TryGetValue((problemEntity.Id, languageCode), out var translation))
                {
                    translation = new ProblemTranslation
                    {
                        Id = Guid.NewGuid(),
                        ProblemId = problemEntity.Id,
                        LanguageCode = languageCode
                    };
                }

                translation.Name = $"IOI {incomingProblem.Index}";
                problemTranslationsToUpsert.Add(translation);
            }
        }

        await _unitOfWork.RanklistRows.InsertOrUpdateAsync(rowsToUpsert);
        await _unitOfWork.ProblemResults.InsertOrUpdateAsync(resultsToUpsert);
        await _unitOfWork.Problems.InsertOrUpdateAsync(problemsToUpsert);
        await _unitOfWork.ProblemTranslations.InsertOrUpdateAsync(problemTranslationsToUpsert);

        await _unitOfWork.Contests.MarkAsLoadedAsync(contestId);
    }


    private static int ParseContestId(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            ? id
            : throw new FormatException($"Invalid IOI contest id: {value}");

    private static int ParseInt(string value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0;

    private static int ParseDuration(string value)
    {
        return TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var duration)
            ? (int)duration.TotalSeconds
            : 0;
    }

    private static long ParseStartTime(string value)
    {
        return DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var startTime)
            ? startTime.ToUnixTimeSeconds()
            : 0;
    }
}
