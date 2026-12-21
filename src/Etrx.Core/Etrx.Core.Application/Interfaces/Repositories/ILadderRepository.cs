using Etrx.Core.Application.Dtos.Problems;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface ILadderRepository
{
    Task<List<LadderLevel>> GetLevelsAsync(CancellationToken cancellationToken);
    Task<List<int>> GetRatingsAsync(LadderQuery query, CancellationToken cancellationToken);
    Task<List<int>> GetDifficultiesAsync(LadderQuery query, CancellationToken cancellationToken);
    Task<LadderResponse> GetLadderAsync(LadderQuery query, CancellationToken cancellationToken, Guid? userId = null);
    Task<LadderResponse> GetAllTagGroupsAsync(int groupOffset, int? groupLimit, CancellationToken cancellationToken);
    Task<List<LadderStatistic>> GetStatisticsAsync(LadderQuery query, CancellationToken cancellationToken);
    Task<LadderParticipantReport> GetParticipantsAsync(LadderQuery query, bool exactTags, CancellationToken cancellationToken);
    Task<LadderReportResponse> GetReportAsync(LadderQuery query, bool exactTags, CancellationToken cancellationToken);
}