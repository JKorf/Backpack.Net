using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Type of stock corporate action
/// </summary>
[JsonConverter(typeof(EnumConverter<CorporateActionType>))]
public enum CorporateActionType
{
    /// <summary>
    /// ["<c>CashDividend</c>"] Cash dividend
    /// </summary>
    [Map("CashDividend")]
    CashDividend,
    /// <summary>
    /// ["<c>SpecialDividend</c>"] Special dividend
    /// </summary>
    [Map("SpecialDividend")]
    SpecialDividend,
    /// <summary>
    /// ["<c>StockDividend</c>"] Stock dividend
    /// </summary>
    [Map("StockDividend")]
    StockDividend,
    /// <summary>
    /// ["<c>ForwardSplit</c>"] Forward split
    /// </summary>
    [Map("ForwardSplit")]
    ForwardSplit,
    /// <summary>
    /// ["<c>ReverseSplit</c>"] Reverse split
    /// </summary>
    [Map("ReverseSplit")]
    ReverseSplit,
    /// <summary>
    /// ["<c>SymbolChange</c>"] Symbol change
    /// </summary>
    [Map("SymbolChange")]
    SymbolChange,
    /// <summary>
    /// ["<c>Unknown</c>"] Unknown
    /// </summary>
    [Map("Unknown")]
    Unknown,
}
