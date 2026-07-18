using System.Security.Cryptography;
using System.Text;
using Stationary.DTO;
using Stationary.ServiceHub.Security;
using Stationary.ServiceHub.Validation;

namespace Stationary.ServiceHub.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(StationaryApiRoutes.Token, (AuthTokenRequest request, JwtOptions options, TokenFactory tokenFactory) =>
        {
            if (!RequestValidator.TryValidate(request, out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var hasValidClient = FixedTimeEquals(request.ClientId, options.DevelopmentClientId)
                && FixedTimeEquals(request.ClientSecret, options.DevelopmentClientSecret);

            if (!hasValidClient)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(tokenFactory.Create(request));
        })
        .AllowAnonymous()
        .WithName("IssueStationaryJwt");

        return app;
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);

        return leftBytes.Length == rightBytes.Length
            && CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
