using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Order status
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderStatus>))]
public enum OrderStatus
{
    /// <summary>
    /// ["<c>Cancelled</c>"] Canceled
    /// </summary>
    [Map("Cancelled")]
    Canceled,
    /// <summary>
    /// ["<c>Expired</c>"] Expired
    /// </summary>
    [Map("Expired")]
    Expired,
    /// <summary>
    /// ["<c>Filled</c>"] Filled
    /// </summary>
    [Map("Filled")]
    Filled,
    /// <summary>
    /// ["<c>New</c>"] New
    /// </summary>
    [Map("New")]
    New,
    /// <summary>
    /// ["<c>PartiallyFilled</c>"] Partially filled
    /// </summary>
    [Map("PartiallyFilled")]
    PartiallyFilled,
    /// <summary>
    /// ["<c>TriggerPending</c>"] Trigger pending
    /// </summary>
    [Map("TriggerPending")]
    TriggerPending,
    /// <summary>
    /// ["<c>TriggerFailed</c>"] Trigger failed
    /// </summary>
    [Map("TriggerFailed")]
    TriggerFailed,
}
