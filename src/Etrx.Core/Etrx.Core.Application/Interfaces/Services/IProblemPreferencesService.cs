using Etrx.Core.Application.Dtos.Problems;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IProblemPreferencesService
{
    Task<ProblemPreferencesResponseDto> GetAsync(Guid userId, CancellationToken cancellationToken, bool ladder = false);
    Task SaveAsync(Guid userId, string? currentHandle, SaveProblemPreferencesRequestDto request, CancellationToken cancellationToken, bool ladder = false);
}
