namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record GetUserTasksProtocolRequestDto
{
    public string[] Tasks { get; init; } = [];
}
