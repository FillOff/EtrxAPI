using System.Text;
using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Domain.Models;
using Etrx.Auth.Application.Options;
using Etrx.Auth.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Etrx.Auth.Infrastructure.Authentication;

public class JwtProvider : IJwtProvider
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly SigningCredentials _signingCredentials;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public JwtProvider(IOptions<JwtOptions> options, TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
        _signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey)),
            SecurityAlgorithms.HmacSha256);
    }

    public AccessToken GenerateAccessToken(User user, Guid sessionId)
    {
        var now = _timeProvider.GetUtcNow();
        var expiresAt = now.Add(_options.AccessTokenLifetime);

        var claims = new Dictionary<string, object>
        {
            [AuthClaimTypes.UserId] = user.Id.ToString(),
            [AuthClaimTypes.SessionId] = sessionId.ToString(),
            [AuthClaimTypes.TokenId] = Guid.NewGuid().ToString("N"),
            [AuthClaimTypes.Role] = user.Role.ToString()
        };

        if (!string.IsNullOrEmpty(user.Email))
        {
            claims[AuthClaimTypes.Email] = user.Email;
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expiresAt.UtcDateTime,
            Claims = claims,
            SigningCredentials = _signingCredentials
        };

        return new AccessToken(_tokenHandler.CreateToken(descriptor), expiresAt);
    }
}
