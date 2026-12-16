using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Sort direction
/// </summary>
[JsonConverter(typeof(EnumConverter<SortDirection>))]
public enum SortDirection
{
    /// <summary>
    /// ["<c>Asc</c>"] Ascending
    /// </summary>
    [Map("Asc")]
    Ascending,
    /// <summary>
    /// ["<c>Desc</c>"] Descending
    /// </summary>
    [Map("Desc")]
    Descending,
}
