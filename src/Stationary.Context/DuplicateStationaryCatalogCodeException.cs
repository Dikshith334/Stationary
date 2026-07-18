namespace Stationary.Context;

public sealed class DuplicateStationaryCatalogCodeException(string catalogCode)
    : Exception($"A stationary item with catalog code '{catalogCode}' already exists.")
{
    public string CatalogCode { get; } = catalogCode;
}
