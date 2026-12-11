using Etrx.Core.Api.Constants;
using Etrx.Core.Application.Interfaces.Services;

namespace Etrx.Core.Api.Services;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId =>
        Guid.TryParse(GetHeader(UserHeaders.UserId), out var id) ? id : null;

    public string? Handle => GetHeader(UserHeaders.Handle) is { Length: > 0 } handle ? handle : null;

    private string? GetHeader(string name) =>
        _httpContextAccessor.HttpContext?.Request.Headers[name].ToString().Trim();
}
