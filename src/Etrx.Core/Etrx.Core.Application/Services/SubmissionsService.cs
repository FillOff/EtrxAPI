using AutoMapper;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Application.Exceptions.BadRequest;
using Etrx.Core.Application.Exceptions.NotFound;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Application.Interfaces.Services;

namespace Etrx.Core.Application.Services;

public class SubmissionsService : ISubmissionsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SubmissionsService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<GetUsersProtocolsResponseDto>> GetUsersProtocolAsync(GetUsersProtocolRequestDto dto)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var result = await _unitOfWork.Submissions.GetUsersProtocolAsync(
            range.From,
            range.Until - 1,
            dto.ContestId);

        return result;
    }

    public async Task<List<DivisionResultResponseDto>> GetDivisionResultsAsync(
        GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetResultFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.Results(facts, dto.Division, dto.ParticipantType);
    }

    public async Task<List<ProtocolUserMatrixResponseDto>> GetResultsMatrixAsync(
        GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetResultFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.UserMatrix(facts);
    }

    public async Task<ProtocolStandingsResponseDto> GetResultsStandingsAsync(
        GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetStandingsFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.Standings(facts, dto.Division);
    }

    public async Task<List<ProtocolUserTypeMatrixResponseDto>> GetResultsByTypeAsync(
        GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetResultFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.UserTypeMatrix(facts, dto.Division);
    }

    public async Task<List<ProtocolTaskDetailResponseDto>> GetResultsTasksAsync(
        string handle, GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetResultFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.Tasks(facts, handle, dto.Division, dto.ParticipantType);
    }

    public async Task<List<ProtocolTagMatrixRowDto>> GetResultsByTagsAsync(
        GetTagResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = dto.AllTime
            ? (From: 0L, Until: 0L)
            : ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
                dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetTagResultFactsAsync(
            range.From, range.Until, dto, cancellationToken);
        return facts.GroupBy(f => new { f.Handle, f.Name, f.Rating, f.Tag })
            .Select(g => new ProtocolTagMatrixRowDto(g.Key.Handle, g.Key.Name, g.Key.Rating, g.Key.Tag,
                g.Select(f => (f.ContestId, f.Index)).Distinct().Count()))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Handle, StringComparer.Ordinal).ToList();
    }

    public async Task<List<ProtocolTagTaskDto>> GetResultsTagTasksAsync(
        string handle, string tag, GetTagResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = dto.AllTime
            ? (From: 0L, Until: 0L)
            : ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
                dto.TYear, dto.TMonth, dto.TDay);
        var tags = tag.Split(" + ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var facts = await _unitOfWork.Submissions.GetTagResultFactsAsync(
            range.From, range.Until, dto with { Tags = tags, ExactTags = true }, cancellationToken);
        return facts.Where(f => string.Equals(f.Handle, handle, StringComparison.OrdinalIgnoreCase))
            .DistinctBy(f => (f.ContestId, f.Index))
            .OrderBy(f => f.ContestId).ThenBy(f => f.Index, StringComparer.OrdinalIgnoreCase)
            .Select(f => new ProtocolTagTaskDto(f.ContestId, f.Index, f.ProblemRating, f.ProblemName, f.Gym, f.Source)).ToList();
    }

    public async Task<List<ProtocolSummaryResponseDto>> GetResultsSummaryAsync(
        GetDivisionResultsRequestDto dto, CancellationToken cancellationToken = default)
    {
        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var facts = await _unitOfWork.Submissions.GetResultFactsAsync(
            range.From, range.Until, dto.ContestId, cancellationToken);
        return ProtocolResultsCalculator.Summary(facts);
    }

    public async Task<List<GetUserProtocolResponseDto>> GetUserProtocolAsync(string handle, GetUserContestProtocolRequestDto dto)
    {
        _ = await _unitOfWork.Users.GetByHandleAsync(handle)
            ?? throw new NotFoundException($"User {handle} not found");

        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var result = await _unitOfWork.Submissions.GetUserProtocolAsync(
            handle,
            range.From,
            range.Until - 1);

        return result;
    }

    public async Task<List<GetUserContestProtocolResponseDto>> GetUserContestProtocolAsync(string handle, int contestId, GetUserContestProtocolRequestDto dto)
    {
        _ = await _unitOfWork.Users.GetByHandleAsync(handle)
            ?? throw new NotFoundException($"User {handle} not found");

        _ = await _unitOfWork.Contests.GetByContestIdAsync(contestId)
            ?? throw new NotFoundException($"Contest {contestId} not found");

        var range = ProtocolDateRange.ToUnix(dto.FYear, dto.FMonth, dto.FDay,
            dto.TYear, dto.TMonth, dto.TDay);
        var submissions = await _unitOfWork.Submissions.GetUserContestProtocolAsync(
            handle, contestId,
            range.From,
            range.Until - 1);
        var response = _mapper.Map<List<GetUserContestProtocolResponseDto>>(submissions);

        return response;
    }

    public async Task<List<ProtocolTaskSubmissionDto>> GetUserTasksProtocolAsync(string handle, string[] tasks,
        CancellationToken cancellationToken = default)
    {
        _ = await _unitOfWork.Users.GetByHandleAsync(handle)
            ?? throw new NotFoundException($"User {handle} not found");

        if (tasks is null || tasks.Length == 0)
        {
            throw new BadRequestException("Tasks are required.");
        }

        if (tasks.Length > 2000)
        {
            throw new BadRequestException("Too many tasks.");
        }

        var parsedTasks = new List<(int ContestId, string Index)>(tasks.Length);
        foreach (var task in tasks)
        {
            if (string.IsNullOrWhiteSpace(task))
            {
                continue;
            }

            var separator = task.IndexOf(':');
            if (separator <= 0 || separator == task.Length - 1 ||
                !int.TryParse(task.AsSpan(0, separator), out var contestId) || contestId <= 0)
            {
                throw new BadRequestException("Invalid task identifier.");
            }

            var index = task[(separator + 1)..].Trim();
            if (index.Length == 0 || index.Length > RequestLimits.MaxProblemIndexLength)
            {
                throw new BadRequestException("Invalid task identifier.");
            }

            parsedTasks.Add((contestId, index));
        }

        if (parsedTasks.Count == 0)
        {
            throw new BadRequestException("Tasks are required.");
        }

        return await _unitOfWork.Submissions.GetUserTasksProtocolAsync(handle, parsedTasks, cancellationToken);
    }
}
