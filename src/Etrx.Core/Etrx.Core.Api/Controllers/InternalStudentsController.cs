using Etrx.Core.Application.Dtos.Users;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("internal/students")]
[ApiExplorerSettings(IgnoreApi = true)]
public class InternalStudentsController : ControllerBase
{
    private readonly IStudentLinkService _studentLinkService;

    public InternalStudentsController(IStudentLinkService studentLinkService)
    {
        _studentLinkService = studentLinkService;
    }

    [HttpPost("dl-link")]
    public async Task<IActionResult> LinkDlStudentAsync(LinkDlStudentRequestDto request, CancellationToken cancellationToken)
    {
        return Ok(await _studentLinkService.LinkDlStudentAsync(request, cancellationToken));
    }
}
