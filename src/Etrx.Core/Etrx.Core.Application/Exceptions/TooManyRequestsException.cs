namespace Etrx.Core.Application.Exceptions;

public sealed class TooManyRequestsException : RequestException
{
    public TooManyRequestsException(string message) : base(message)
    {
    }
}
