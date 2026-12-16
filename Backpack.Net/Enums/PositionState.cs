using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Position state
/// </summary>
[JsonConverter(typeof(EnumConverter<PositionState>))]
public enum PositionState
{
    /// <summary>
    /// ["<c>Open</c>"] Open position
    /// </summary>
    [Map("Open")]
    Open,
    /// <summary>
    /// ["<c>Closed</c>"] Closed position
    /// </summary>
    [Map("Closed")]
    Closed
}
