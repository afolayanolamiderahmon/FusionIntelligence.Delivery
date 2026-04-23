namespace FusionIntelligence.Delivery.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = default!;
    public string Audience { get; set; } = default!;
    public string SigningKey { get; set; } = default!;
    public int AccessTokenHours { get; set; } = 60;
}

public sealed class DemoCredentialsOptions
{
    public const string SectionName = "DemoCredentials";

    public string Username { get; set; } = "admin";
    public string Password { get; set; } = "Password123!";
}
