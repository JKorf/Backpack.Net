using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Book status
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderBookStatus>))]
public enum OrderBookStatus
{
    /// <summary>
    /// ["<c>Open</c>"] No restrictions
    /// </summary>
    [Map("Open")]
    Open,
    /// <summary>
    /// ["<c>Closed</c>"] Closed
    /// </summary>
    [Map("Closed")]
    Closed,
    /// <summary>
    /// ["<c>CancelOnly</c>"] Only cancel allowed
    /// </summary>
    [Map("CancelOnly")]
    CancelOnly,
    /// <summary>
    /// ["<c>LimitOnly</c>"] Only limit orders allowed
    /// </summary>
    [Map("LimitOnly")]
    LimitOnly,
    /// <summary>
    /// ["<c>PostOnly</c>"] Only post-only orders allowed
    /// </summary>
    [Map("PostOnly")]
    PostOnly,
}
