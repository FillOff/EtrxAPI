using Etrx.Core.Application.Dtos.Problems;

namespace Etrx.Core.Application.Interfaces.Api;

public interface ICodeforcesProgressClient
{
    Task<Dictionary<(int ContestId, string Index), ProgressFacts>> GetHistoryAsync(string handle, CancellationToken cancellationToken);
}
