using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Domain.Models;

namespace Etrx.Auth.Infrastructure.Authentication;

public class RefreshTokenProvider : IRefreshTokenProvider
{
    private const int TokenBytes = 64;

    public GeneratedRefreshToken Generate()
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));
        return new GeneratedRefreshToken(token, ComputeHash(token));
    }

    public string ComputeHash(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
