namespace TechMove.Web.Services.ApiClients;

public class ApiClientOptions
{
    public const string SectionName = "ApiClient";

    public string BaseUrl { get; set; } = "http://localhost:5105/";

    public string TokenEndpoint { get; set; } = "api/auth/token";

    public string ServiceUsername { get; set; } = "techmove-web";

    public string ServicePassword { get; set; } = "TechMoveWeb!2026";
}
