using Stationary.DMO;

namespace Stationary.Context;

public interface IStationaryRepository
{
    Task<IReadOnlyCollection<StationaryItemDocument>> ListAsync(CancellationToken cancellationToken);

    Task<StationaryItemDocument?> GetByIdAsync(string id, CancellationToken cancellationToken);

    Task<StationaryItemDocument> CreateAsync(StationaryItemDocument item, CancellationToken cancellationToken);

    Task<bool> ReplaceAsync(string id, StationaryItemDocument item, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
