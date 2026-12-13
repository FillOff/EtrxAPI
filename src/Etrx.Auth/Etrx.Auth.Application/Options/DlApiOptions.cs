namespace Etrx.Auth.Application.Options;

public class DlApiOptions
{
    public const string SectionName = "DlApi";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 10;

    public string SessionCookieName { get; set; } = string.Empty;
}
