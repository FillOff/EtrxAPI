namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record GetTagResultsRequestDto
{
    public int FDay { get; init; } = 1;
    public int FMonth { get; init; } = 1;
    public int FYear { get; init; } = 2;
    public int TDay { get; init; } = 1;
    public int TMonth { get; init; } = 1;
    public int TYear { get; init; } = 2;
    public string Division { get; init; } = string.Empty;
    public int? Difficulty { get; init; }
    public int? Rating { get; init; }
    public string[] Tags { get; init; } = [];
    public bool ExactTags { get; init; }
    public int? ContestId { get; init; }
    public bool AllTime { get; init; }
}
