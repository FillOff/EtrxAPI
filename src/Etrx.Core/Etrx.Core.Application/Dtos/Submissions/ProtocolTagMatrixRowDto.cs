namespace Etrx.Core.Application.Dtos.Submissions;

public sealed record ProtocolTagMatrixRowDto(
    string Handle, string Name, int Rating, string Tag, int Count);
