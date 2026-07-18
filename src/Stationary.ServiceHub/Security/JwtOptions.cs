namespace Stationary.ServiceHub.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "DikshithStationaryServiceHub";

    public string Audience { get; set; } = "StationaryFrontendAndModules";

    public string SigningKey { get; set; } = "DikshithStationaryDevelopmentSigningKey2026!";

    public int TokenMinutes { get; set; } = 240;

    public string DevelopmentClientId { get; set; } = "dikshith-stationary-dashboard";

    public string DevelopmentClientSecret { get; set; } = "stationary-demo-secret";
}
