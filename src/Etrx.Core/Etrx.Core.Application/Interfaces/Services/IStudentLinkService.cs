using Etrx.Core.Application.Dtos.Users;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IStudentLinkService
{
    Task<LinkDlStudentResponseDto> LinkDlStudentAsync(LinkDlStudentRequestDto request, CancellationToken cancellationToken);
}
