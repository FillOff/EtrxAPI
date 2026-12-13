using Etrx.Core.Application.Dtos.RanklistRows;
using Etrx.Core.Application.Queries;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IRanklistRowsRepository : IGenericRepository<RanklistRow>
{
    new Task<List<RanklistRow>> GetAllAsync();
    Task<List<RanklistRow>> GetByContestIdAsync(int contestId);
    Task<List<GetRanklistRowsResponseDto>> GetByContestIdWithSortAndFilterAsync(RanklistQueryParameters parameters);
}