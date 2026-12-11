using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Api;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;

namespace Etrx.Loaders.IoiCodeforces.Application.Services;

public class IoiCodeforcesLoaderService : IIoiCodeforcesLoaderService
{
    private readonly IIoiCodeforcesApiService _apiService;
    private readonly IIoiCodeforcesService _ioiCodeforcesService;
    private readonly IUnitOfWork _unitOfWork;

    public IoiCodeforcesLoaderService(
        IIoiCodeforcesApiService apiService,
        IIoiCodeforcesService ioiCodeforcesService,
        IUnitOfWork unitOfWork)
    {
        _apiService = apiService;
        _ioiCodeforcesService = ioiCodeforcesService;
        _unitOfWork = unitOfWork;
    }

    public async Task UpdateContestsAsync()
    {
        var contests = await _apiService.GetContestsAsync();
        await _ioiCodeforcesService.PostContestsAsync(contests, Languages.Ru);
        await _ioiCodeforcesService.PostContestsAsync(contests, Languages.En);
    }

    public async Task UpdateRanklistRowsByContestIdAsync(int contestId)
    {
        _ = await _unitOfWork.Contests.GetByContestIdAsync(contestId)
            ?? throw new Exception("Contest not found");

        var ranklistRows = await _apiService.GetRanklistRowsByContestIdAsync(contestId);
        await _ioiCodeforcesService.PostRanklistRowsAsync(contestId, ranklistRows);
    }
}
