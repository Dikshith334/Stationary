using System.ComponentModel.DataAnnotations;

namespace Stationary.DTO;

public sealed class AuthTokenRequest
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string ClientId { get; init; } = string.Empty;

    [Required]
    [StringLength(120, MinimumLength = 8)]
    public string ClientSecret { get; init; } = string.Empty;

    [StringLength(80)]
    public string ModuleName { get; init; } = "dashboard";
}

public sealed record AuthTokenResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAtUtc,
    string Issuer,
    string Audience);
