namespace DotNET_service.Options;

public sealed class BackendApiOptions
{
    public const string SectionName = "BackendApi";

    public string BaseUrl { get; set; } = "http://localhost:5007/api/v1";
    public string LoginEndpoint { get; set; } = "auth/login";
    public string Username { get; set; } = "admin@school-admin.com";
    public string Password { get; set; } = "3OU4zn3q6Zh9";
}
