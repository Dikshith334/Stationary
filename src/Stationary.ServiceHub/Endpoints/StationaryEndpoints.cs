using Stationary.Context;
using Stationary.DTO;
using Stationary.ServiceHub.Infrastructure;
using Stationary.ServiceHub.Validation;

namespace Stationary.ServiceHub.Endpoints;

public static class StationaryEndpoints
{
    public static IEndpointRouteBuilder MapStationaryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(StationaryApiRoutes.Health, CheckHealthAsync)
            .AllowAnonymous()
            .WithName("StationaryHealth");

        app.MapGet(StationaryApiRoutes.Info, () => Results.Ok(new
        {
            service = "Dikshith Stationary ServiceHub",
            framework = ".NET 10",
            database = "MongoDB",
            authentication = "JWT bearer over HTTPS",
            projects = new[] { "Stationary.DTO", "Stationary.DMO", "Stationary.Context", "Stationary.ServiceHub", "mongo-init" },
            protectedRoutes = new[]
            {
                StationaryApiRoutes.Items,
                StationaryApiRoutes.ItemById,
                StationaryApiRoutes.PartnerCatalog,
                StationaryApiRoutes.PartnerRequests
            }
        }))
        .AllowAnonymous()
        .WithName("StationaryInfo");

        app.MapGet(StationaryApiRoutes.Items, async (IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            var items = await repository.ListAsync(cancellationToken);
            return Results.Ok(items.Select(item => item.ToDto()));
        })
        .RequireAuthorization()
        .WithName("ListStationaryItems");

        app.MapGet(StationaryApiRoutes.ItemById, async (string id, IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            var item = await repository.GetByIdAsync(id, cancellationToken);
            return item is null ? Results.NotFound() : Results.Ok(item.ToDto());
        })
        .RequireAuthorization()
        .WithName("GetStationaryItem");

        app.MapPost(StationaryApiRoutes.Items, async (CreateStationaryItemRequest request, IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            if (!RequestValidator.TryValidate(request, out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            try
            {
                var created = await repository.CreateAsync(request.ToDocument(), cancellationToken);
                return Results.Created($"/api/stationary/items/{created.Id}", created.ToDto());
            }
            catch (DuplicateStationaryCatalogCodeException exception)
            {
                return Results.Conflict(new { message = exception.Message, exception.CatalogCode });
            }
        })
        .RequireAuthorization()
        .WithName("CreateStationaryItem");

        app.MapPut(StationaryApiRoutes.ItemById, async (string id, UpdateStationaryItemRequest request, IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            if (!RequestValidator.TryValidate(request, out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            try
            {
                var document = request.ToDocument(id);
                var replaced = await repository.ReplaceAsync(id, document, cancellationToken);
                return replaced ? Results.Ok(document.ToDto()) : Results.NotFound();
            }
            catch (DuplicateStationaryCatalogCodeException exception)
            {
                return Results.Conflict(new { message = exception.Message, exception.CatalogCode });
            }
        })
        .RequireAuthorization()
        .WithName("UpdateStationaryItem");

        app.MapDelete(StationaryApiRoutes.ItemById, async (string id, IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            var deleted = await repository.DeleteAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization()
        .WithName("DeleteStationaryItem");

        app.MapGet(StationaryApiRoutes.PartnerCatalog, async (IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            var items = await repository.ListAsync(cancellationToken);
            var catalog = items.Select(item => new StationaryPartnerCatalogDto(
                item.CatalogCode,
                item.ShelfLabel,
                item.StationaryType,
                item.FormatSize,
                item.WritingSpec,
                item.AvailableUnits,
                item.RetailRupees));

            return Results.Ok(catalog);
        })
        .RequireAuthorization()
        .WithName("StationaryPartnerCatalog");

        app.MapPost(StationaryApiRoutes.PartnerRequests, async (PartnerStationaryRequest request, IStationaryRepository repository, CancellationToken cancellationToken) =>
        {
            if (!RequestValidator.TryValidate(request, out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var items = await repository.ListAsync(cancellationToken);
            var candidates = items
                .Where(item => string.IsNullOrWhiteSpace(request.PreferredStationaryType)
                    || item.StationaryType.Contains(request.PreferredStationaryType, StringComparison.OrdinalIgnoreCase))
                .Where(item => request.MaxRetailRupees is null || item.RetailRupees <= request.MaxRetailRupees)
                .Where(item => item.AvailableUnits >= request.RequiredUnits)
                .OrderByDescending(item => item.ExamKitReady)
                .ThenBy(item => item.RetailRupees)
                .Take(5)
                .Select(item => new PartnerStationaryRecommendation(
                    item.CatalogCode,
                    item.ShelfLabel,
                    $"{item.FormatSize} {item.WritingSpec} for {request.UseCase}",
                    item.AvailableUnits,
                    item.RetailRupees))
                .ToArray();

            return Results.Ok(new PartnerStationaryResponse(
                request.ModuleName,
                request.UseCase,
                DateTimeOffset.UtcNow,
                candidates));
        })
        .RequireAuthorization()
        .WithName("StationaryPartnerRequests");

        return app;
    }

    private static async Task<IResult> CheckHealthAsync(StationaryDbContext context, CancellationToken cancellationToken)
    {
        try
        {
            await context.PingAsync(cancellationToken);
            return Results.Ok(new { status = "healthy", mongo = "reachable", checkedAtUtc = DateTimeOffset.UtcNow });
        }
        catch (Exception exception)
        {
            return Results.Problem(
                title: "Stationary MongoDB is not reachable",
                detail: exception.Message,
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
