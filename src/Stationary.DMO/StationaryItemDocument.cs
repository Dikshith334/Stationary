using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stationary.DMO;

public sealed class StationaryItemDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("catalogCode")]
    public string CatalogCode { get; set; } = string.Empty;

    [BsonElement("shelfLabel")]
    public string ShelfLabel { get; set; } = string.Empty;

    [BsonElement("stationaryType")]
    public string StationaryType { get; set; } = string.Empty;

    [BsonElement("materialGrade")]
    public string MaterialGrade { get; set; } = string.Empty;

    [BsonElement("writingSpec")]
    public string WritingSpec { get; set; } = string.Empty;

    [BsonElement("formatSize")]
    public string FormatSize { get; set; } = string.Empty;

    [BsonElement("bundleCount")]
    public int BundleCount { get; set; }

    [BsonElement("shadeSet")]
    public string ShadeSet { get; set; } = string.Empty;

    [BsonElement("rackSlot")]
    public string RackSlot { get; set; } = string.Empty;

    [BsonElement("restockFloor")]
    public int RestockFloor { get; set; }

    [BsonElement("availableUnits")]
    public int AvailableUnits { get; set; }

    [BsonElement("retailRupees")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal RetailRupees { get; set; }

    [BsonElement("examKitReady")]
    public bool ExamKitReady { get; set; }

    [BsonElement("lastCheckedUtc")]
    public DateTime LastCheckedUtc { get; set; } = DateTime.UtcNow;
}
