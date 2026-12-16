using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Operation scheduled for a corporate action
/// </summary>
[JsonConverter(typeof(EnumConverter<CorporateActionStep>))]
public enum CorporateActionStep
{
    /// <summary>
    /// ["<c>OnchainRebase</c>"] On chain rebase
    /// </summary>
    [Map("OnchainRebase")]
    OnChainRebase,
    /// <summary>
    /// ["<c>ExchangePayout</c>"] Exchange payout
    /// </summary>
    [Map("ExchangePayout")]
    ExchangePayout,
    /// <summary>
    /// ["<c>Split</c>"] Split
    /// </summary>
    [Map("Split")]
    Split,
    /// <summary>
    /// ["<c>OnchainSplit</c>"] On chain split
    /// </summary>
    [Map("OnchainSplit")]
    OnChainSplit,
}
