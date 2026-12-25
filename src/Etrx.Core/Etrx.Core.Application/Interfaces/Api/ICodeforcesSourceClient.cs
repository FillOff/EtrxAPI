using Etrx.Core.Application.Dtos.Submissions;

namespace Etrx.Core.Application.Interfaces.Api;

public interface ICodeforcesSourceClient
{
    Task<CodeforcesSourceResponseDto?> GetSourceAsync(
        int contestId,
        ulong submissionId,
        bool gym,
        string? source,
        CancellationToken cancellationToken = default);
}
