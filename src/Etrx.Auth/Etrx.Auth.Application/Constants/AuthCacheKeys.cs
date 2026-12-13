namespace Etrx.Auth.Application.Constants;

public static class AuthCacheKeys
{
    public const string RevokedSessionPrefix = "etrx:auth:revoked-session:";

    public static string RevokedSession(Guid sessionId) => $"{RevokedSessionPrefix}{sessionId:N}";
}
