using Stationary.DMO;
using Stationary.DTO;

namespace Stationary.ServiceHub.Infrastructure;

public static class StationaryMappings
{
    public static StationaryItemDto ToDto(this StationaryItemDocument document)
    {
        return new StationaryItemDto(
            document.Id ?? string.Empty,
            document.CatalogCode,
            document.ShelfLabel,
            document.StationaryType,
            document.MaterialGrade,
            document.WritingSpec,
            document.FormatSize,
            document.BundleCount,
            document.ShadeSet,
            document.RackSlot,
            document.RestockFloor,
            document.AvailableUnits,
            document.RetailRupees,
            document.ExamKitReady,
            document.LastCheckedUtc);
    }

    public static StationaryItemDocument ToDocument(this CreateStationaryItemRequest request)
    {
        return new StationaryItemDocument
        {
            CatalogCode = Clean(request.CatalogCode),
            ShelfLabel = Clean(request.ShelfLabel),
            StationaryType = Clean(request.StationaryType),
            MaterialGrade = Clean(request.MaterialGrade),
            WritingSpec = Clean(request.WritingSpec),
            FormatSize = Clean(request.FormatSize),
            BundleCount = request.BundleCount,
            ShadeSet = Clean(request.ShadeSet),
            RackSlot = Clean(request.RackSlot),
            RestockFloor = request.RestockFloor,
            AvailableUnits = request.AvailableUnits,
            RetailRupees = request.RetailRupees,
            ExamKitReady = request.ExamKitReady,
            LastCheckedUtc = DateTime.UtcNow
        };
    }

    public static StationaryItemDocument ToDocument(this UpdateStationaryItemRequest request, string id)
    {
        return new StationaryItemDocument
        {
            Id = id,
            CatalogCode = Clean(request.CatalogCode),
            ShelfLabel = Clean(request.ShelfLabel),
            StationaryType = Clean(request.StationaryType),
            MaterialGrade = Clean(request.MaterialGrade),
            WritingSpec = Clean(request.WritingSpec),
            FormatSize = Clean(request.FormatSize),
            BundleCount = request.BundleCount,
            ShadeSet = Clean(request.ShadeSet),
            RackSlot = Clean(request.RackSlot),
            RestockFloor = request.RestockFloor,
            AvailableUnits = request.AvailableUnits,
            RetailRupees = request.RetailRupees,
            ExamKitReady = request.ExamKitReady,
            LastCheckedUtc = DateTime.UtcNow
        };
    }

    private static string Clean(string value)
    {
        return value.Trim();
    }
}
