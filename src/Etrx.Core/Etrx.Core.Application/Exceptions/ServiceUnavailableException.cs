namespace Etrx.Core.Application.Exceptions;

public class ServiceUnavailableException : RequestException
{
    public ServiceUnavailableException(string message) : base(message)
    {
    }
}
