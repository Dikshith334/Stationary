using MongoDB.Bson;
using MongoDB.Driver;
using Stationary.DMO;

namespace Stationary.Context;

public sealed class StationaryDbContext
{
    private readonly IMongoDatabase _database;

    public StationaryDbContext(StationaryMongoOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(options.ConnectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.DatabaseName);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.CollectionName);

        var client = new MongoClient(options.ConnectionString);
        _database = client.GetDatabase(options.DatabaseName);
        Items = _database.GetCollection<StationaryItemDocument>(options.CollectionName);
    }

    public IMongoCollection<StationaryItemDocument> Items { get; }

    public async Task PingAsync(CancellationToken cancellationToken)
    {
        await _database.RunCommandAsync<BsonDocument>(
            new BsonDocument("ping", 1),
            cancellationToken: cancellationToken);
    }
}
