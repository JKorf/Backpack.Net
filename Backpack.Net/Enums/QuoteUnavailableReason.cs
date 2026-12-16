using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Reason a stock quote is unavailable
/// </summary>
[JsonConverter(typeof(EnumConverter<QuoteUnavailableReason>))]
public enum QuoteUnavailableReason
{
    /// <summary>
    /// ["<c>quoterUnavailable</c>"] Quoter unavailable
    /// </summary>
    [Map("quoterUnavailable")]
    QuoterUnavailable,
    /// <summary>
    /// ["<c>symbolNotQuoted</c>"] Symbol not quoted
    /// </summary>
    [Map("symbolNotQuoted")]
    SymbolNotQuoted,
    /// <summary>
    /// ["<c>symbolDisabled</c>"] Symbol disabled
    /// </summary>
    [Map("symbolDisabled")]
    SymbolDisabled,
    /// <summary>
    /// ["<c>noActiveSession</c>"] No active session
    /// </summary>
    [Map("noActiveSession")]
    NoActiveSession,
    /// <summary>
    /// ["<c>marketHoliday</c>"] Market holiday
    /// </summary>
    [Map("marketHoliday")]
    MarketHoliday,
    /// <summary>
    /// ["<c>priceUnavailable</c>"] Price unavailable
    /// </summary>
    [Map("priceUnavailable")]
    PriceUnavailable,
    /// <summary>
    /// ["<c>stalePrice</c>"] Stale price
    /// </summary>
    [Map("stalePrice")]
    StalePrice,
    /// <summary>
    /// ["<c>quantityBelowMinimum</c>"] Quantity below minimum
    /// </summary>
    [Map("quantityBelowMinimum")]
    QuantityBelowMinimum,
    /// <summary>
    /// ["<c>quantityAboveMaximum</c>"] Quantity above maximum
    /// </summary>
    [Map("quantityAboveMaximum")]
    QuantityAboveMaximum,
    /// <summary>
    /// ["<c>quantityStepSize</c>"] Quantity does not match the step size
    /// </summary>
    [Map("quantityStepSize")]
    QuantityStepSize,
}
