using System.Security.Claims;
using Etrx.Auth.Application.Constants;

namespace Etrx.Auth.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst(AuthClaimTypes.UserId)?.Value, out var id) ? id : null;

    public static Guid? GetSessionId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst(AuthClaimTypes.SessionId)?.Value, out var id) ? id : null;
}
