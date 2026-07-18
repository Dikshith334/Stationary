using MongoDB.Bson;
using MongoDB.Driver;
using Stationary.DMO;

namespace Stationary.Context;

public sealed class MongoStationaryRepository(StationaryDbContext context) : IStationaryRepository
{
    private readonly IMongoCollection<StationaryItemDocument> _items = context.Items;

    public async Task<IReadOnlyCollection<StationaryItemDocument>> ListAsync(CancellationToken cancellationToken)
    {
        return await _items
            .Find(Builders<StationaryItemDocument>.Filter.Empty)
            .SortBy(item => item.RackSlot)
            .ThenBy(item => item.ShelfLabel)
            .ToListAsync(cancellationToken);
    }

    public async Task<StationaryItemDocument?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return null;
        }

        return await _items
            .Find(item => item.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<StationaryItemDocument> CreateAsync(StationaryItemDocument item, CancellationToken cancellationToken)
    {
        try
        {
            await _items.InsertOneAsync(item, cancellationToken: cancellationToken);
            return item;
        }
        catch (MongoWriteException exception) when (exception.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            throw new DuplicateStationaryCatalogCodeException(item.CatalogCode);
        }
    }

    public async Task<bool> ReplaceAsync(string id, StationaryItemDocument item, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return false;
        }

        item.Id = id;

        try
        {
            var result = await _items.ReplaceOneAsync(
                document => document.Id == id,
                item,
                cancellationToken: cancellationToken);

            return result.MatchedCount == 1;
        }
        catch (MongoWriteException exception) when (exception.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            throw new DuplicateStationaryCatalogCodeException(item.CatalogCode);
        }
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return false;
        }

        var result = await _items.DeleteOneAsync(item => item.Id == id, cancellationToken);
        return result.DeletedCount == 1;
    }
}
