using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface ISubmissionsRepository : IGenericRepository<Submission>
{
    Task<List<GetUsersProtocolsResponseDto>> GetUsersProtocolAsync(long unixFrom, long unixTo, int? contestId);
    Task<List<ProtocolResultFactDto>> GetResultFactsAsync(
        long unixFrom, long unixUntil, int? contestId, CancellationToken cancellationToken = default);
    Task<List<ProtocolStandingsFactDto>> GetStandingsFactsAsync(
        long unixFrom, long unixUntil, int? contestId, CancellationToken cancellationToken = default);
    Task<List<ProtocolTagResultFactDto>> GetTagResultFactsAsync(
        long unixFrom, long unixUntil, GetTagResultsRequestDto dto, CancellationToken cancellationToken = default);
    Task<List<GetUserProtocolResponseDto>> GetUserProtocolAsync(string handle, long unixFrom, long unixTo);
    Task<List<Submission>> GetUserContestProtocolAsync(string handle, int contestId, long unixFrom, long unixTo);
    Task<List<ProtocolTaskSubmissionDto>> GetUserTasksProtocolAsync(string handle,
        IReadOnlyCollection<(int ContestId, string Index)> tasks, CancellationToken cancellationToken = default);
    Task<List<Submission>> GetBySubmissionIdsAsync(List<ulong> submissionIds);
}
