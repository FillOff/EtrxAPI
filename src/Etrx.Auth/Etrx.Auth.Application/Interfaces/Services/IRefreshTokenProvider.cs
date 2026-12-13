using Etrx.Auth.Domain.Models;

namespace Etrx.Auth.Application.Interfaces.Services;

public interface IRefreshTokenProvider
{
    GeneratedRefreshToken Generate();
    string ComputeHash(string refreshToken);
}
