using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Borrow and lend history interval
/// </summary>
[JsonConverter(typeof(EnumConverter<BorrowLendInterval>))]
public enum BorrowLendInterval
{
    /// <summary>
    /// ["<c>1d</c>"] One day
    /// </summary>
    [Map("1d")]
    OneDay,
    /// <summary>
    /// ["<c>1w</c>"] One week
    /// </summary>
    [Map("1w")]
    OneWeek,
    /// <summary>
    /// ["<c>1month</c>"] One month
    /// </summary>
    [Map("1month")]
    OneMonth,
    /// <summary>
    /// ["<c>1year</c>"] One year
    /// </summary>
    [Map("1year")]
    OneYear,
}
