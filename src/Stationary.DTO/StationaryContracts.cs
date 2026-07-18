using System.ComponentModel.DataAnnotations;

namespace Stationary.DTO;

public sealed record StationaryItemDto(
    string Id,
    string CatalogCode,
    string ShelfLabel,
    string StationaryType,
    string MaterialGrade,
    string WritingSpec,
    string FormatSize,
    int BundleCount,
    string ShadeSet,
    string RackSlot,
    int RestockFloor,
    int AvailableUnits,
    decimal RetailRupees,
    bool ExamKitReady,
    DateTime LastCheckedUtc);

public sealed class CreateStationaryItemRequest
{
    [Required]
    [StringLength(32, MinimumLength = 3)]
    public string CatalogCode { get; init; } = string.Empty;

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string ShelfLabel { get; init; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string StationaryType { get; init; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string MaterialGrade { get; init; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string WritingSpec { get; init; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string FormatSize { get; init; } = string.Empty;

    [Range(1, 500)]
    public int BundleCount { get; init; }

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string ShadeSet { get; init; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string RackSlot { get; init; } = string.Empty;

    [Range(0, 10000)]
    public int RestockFloor { get; init; }

    [Range(0, 100000)]
    public int AvailableUnits { get; init; }

    [Range(1, 100000)]
    public decimal RetailRupees { get; init; }

    public bool ExamKitReady { get; init; }
}

public sealed class UpdateStationaryItemRequest
{
    [Required]
    [StringLength(32, MinimumLength = 3)]
    public string CatalogCode { get; init; } = string.Empty;

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string ShelfLabel { get; init; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string StationaryType { get; init; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string MaterialGrade { get; init; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    public string WritingSpec { get; init; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string FormatSize { get; init; } = string.Empty;

    [Range(1, 500)]
    public int BundleCount { get; init; }

    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string ShadeSet { get; init; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string RackSlot { get; init; } = string.Empty;

    [Range(0, 10000)]
    public int RestockFloor { get; init; }

    [Range(0, 100000)]
    public int AvailableUnits { get; init; }

    [Range(1, 100000)]
    public decimal RetailRupees { get; init; }

    public bool ExamKitReady { get; init; }
}

public sealed record StationaryPartnerCatalogDto(
    string CatalogCode,
    string ShelfLabel,
    string StationaryType,
    string FormatSize,
    string WritingSpec,
    int AvailableUnits,
    decimal RetailRupees);

public sealed class PartnerStationaryRequest
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string ModuleName { get; init; } = string.Empty;

    [Required]
    [StringLength(140, MinimumLength = 4)]
    public string UseCase { get; init; } = string.Empty;

    [Range(1, 10000)]
    public int RequiredUnits { get; init; }

    [StringLength(60)]
    public string? PreferredStationaryType { get; init; }

    [Range(1, 100000)]
    public decimal? MaxRetailRupees { get; init; }
}

public sealed record PartnerStationaryRecommendation(
    string CatalogCode,
    string ShelfLabel,
    string SuggestedUse,
    int AvailableUnits,
    decimal RetailRupees);

public sealed record PartnerStationaryResponse(
    string ModuleName,
    string UseCase,
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyCollection<PartnerStationaryRecommendation> Recommendations);
