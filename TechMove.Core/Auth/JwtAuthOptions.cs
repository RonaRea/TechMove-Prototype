namespace TechMove.Core.Auth;

public class JwtAuthOptions
{
    public const string SectionName = "JwtAuth";

    public string Issuer { get; set; } = "TechMove.Api";

    public string Audience { get; set; } = "TechMove.Clients";

    public string SigningKey { get; set; } = "techmove-development-signing-key-with-32-chars";

    public int ExpirationMinutes { get; set; } = 30;
}