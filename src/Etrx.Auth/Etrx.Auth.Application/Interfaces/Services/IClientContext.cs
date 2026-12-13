namespace Etrx.Auth.Application.Interfaces.Services;

public interface IClientContext
{
    string? UserAgent { get; }
    string? IpAddress { get; }
}
