namespace Etrx.Auth.Application.Options;

public class CoreApiOptions
{
    public const string SectionName = "CoreApi";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 5;
}
