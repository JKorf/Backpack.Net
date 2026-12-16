using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Action when an order would trade against another order from the same user
/// </summary>
[JsonConverter(typeof(EnumConverter<SelfTradePrevention>))]
public enum SelfTradePrevention
{
    /// <summary>
    /// ["<c>RejectTaker</c>"] Reject the incoming order
    /// </summary>
    [Map("RejectTaker")]
    RejectTaker,
    /// <summary>
    /// ["<c>RejectMaker</c>"] Reject the resting order
    /// </summary>
    [Map("RejectMaker")]
    RejectMaker,
    /// <summary>
    /// ["<c>RejectBoth</c>"] Reject both orders
    /// </summary>
    [Map("RejectBoth")]
    RejectBoth,
    /// <summary>
    /// ["<c>Allow</c>"] Allow matching against your own orders
    /// </summary>
    [Map("Allow")]
    Allow,
}
