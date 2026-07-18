namespace Stationary.Context;

public sealed class StationaryMongoOptions
{
    public const string SectionName = "StationaryMongo";

    public string ConnectionString { get; set; } = "mongodb://localhost:27018";

    public string DatabaseName { get; set; } = "dikshith_stationary";

    public string CollectionName { get; set; } = "stationary_items";
}
