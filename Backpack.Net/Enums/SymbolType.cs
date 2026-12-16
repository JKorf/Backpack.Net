using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Symbol type
/// </summary>
[JsonConverter(typeof(EnumConverter<SymbolType>))]
public enum SymbolType
{
    /// <summary>
    /// ["<c>SPOT</c>"] Spot
    /// </summary>
    [Map("SPOT")]
    Spot,
    /// <summary>
    /// ["<c>PERP</c>"] Perpetual
    /// </summary>
    [Map("PERP")]
    Perpetual,
    /// <summary>
    /// ["<c>IPERP</c>"] I perpetual
    /// </summary>
    [Map("IPERP")]
    IPerpetual,
    /// <summary>
    /// ["<c>DATED</c>"] Dated futures
    /// </summary>
    [Map("DATED")]
    Dated,
    /// <summary>
    /// ["<c>PREDICTION</c>"] Prediction
    /// </summary>
    [Map("PREDICTION")]
    Prediction,
    /// <summary>
    /// ["<c>RFQ</c>"] Request for quote
    /// </summary>
    [Map("RFQ")]
    Rfq,
    /// <summary>
    /// ["<c>OPTION</c>"] Option
    /// </summary>
    [Map("OPTION")]
    Option,
}
