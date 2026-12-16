using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Position margin mode
/// </summary>
[JsonConverter(typeof(EnumConverter<MarginMode>))]
public enum MarginMode
{
    /// <summary>
    /// ["<c>Cross</c>"] Cross margin
    /// </summary>
    [Map("Cross")]
    Cross,
    /// <summary>
    /// ["<c>Isolated</c>"] Isolated margin
    /// </summary>
    [Map("Isolated")]
    Isolated
}
