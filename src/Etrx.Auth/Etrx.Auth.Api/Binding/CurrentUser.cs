namespace Etrx.Auth.Api.Binding;

public record CurrentUser(
    Guid UserId,
    Guid SessionId
);
