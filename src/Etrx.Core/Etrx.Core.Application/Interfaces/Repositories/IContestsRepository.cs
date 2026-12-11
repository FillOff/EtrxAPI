using Etrx.Core.Application.Dtos.Common;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Application.Specifications;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IContestsRepository : IGenericRepository<Contest>
{
    new Task<List<Contest>> GetAllAsync();
    Task<Contest?> GetByContestIdAsync(int key);
    Task<List<Contest>> GetLast10Async();
    Task<List<Contest>> GetByContestIdsAsync(List<int> contestIds);
    Task MarkAsLoadedAsync(int contestId);
    Task IncrementSyncAttemptsAsync(int contestId);
    Task<PagedResultDto<TResult>> GetPagedAsync<TResult>(BaseSpecification<Contest> spec, PaginationQueryParameters pagination, string lang);
    Task<List<string>> GetAllDivisionsAsync();
    }