namespace Etrx.Auth.Application.Constants;

public static class AuthLimits
{
    public const int EmailMaxLength = 20;
    public const int LoginEmailMaxLength = 256;
    public const int UsernameMaxLength = 64;
    public const int NameMaxLength = 20;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 100;

    public const int RefreshTokenMaxLength = 256;
    public const int ExternalSessionIdMaxLength = 128;
}
