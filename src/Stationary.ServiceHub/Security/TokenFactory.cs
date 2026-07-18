using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Stationary.DTO;

namespace Stationary.ServiceHub.Security;

public sealed class TokenFactory(JwtOptions options)
{
    public AuthTokenResponse Create(AuthTokenRequest request)
    {
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(options.TokenMinutes);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            Expires = expiresAt.UtcDateTime,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", request.ClientId),
                new Claim("module", request.ModuleName),
                new Claim("scope", "stationary.read stationary.write stationary.partner")
            }),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        };

        var handler = new JsonWebTokenHandler();
        var accessToken = handler.CreateToken(descriptor);

        return new AuthTokenResponse(accessToken, "Bearer", expiresAt, options.Issuer, options.Audience);
    }
}
