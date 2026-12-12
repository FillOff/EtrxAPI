namespace Etrx.Core.Application.Interfaces.Services;

public interface ICurrentUser
{
    Guid? UserId { get; }
}
