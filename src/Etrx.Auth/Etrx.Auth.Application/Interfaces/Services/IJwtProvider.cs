using Etrx.Auth.Domain.Models;
using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Application.Interfaces.Services;

public interface IJwtProvider
{
    AccessToken GenerateAccessToken(User user, Guid sessionId);
}
