using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Borrow and lend availability
/// </summary>
[JsonConverter(typeof(EnumConverter<BorrowLendStatus>))]
public enum BorrowLendStatus
{
    /// <summary>
    /// ["<c>Open</c>"] Open
    /// </summary>
    [Map("Open")]
    Open,
    /// <summary>
    /// ["<c>Closed</c>"] Closed
    /// </summary>
    [Map("Closed")]
    Closed,
    /// <summary>
    /// ["<c>RepayOnly</c>"] Only repayments allowed
    /// </summary>
    [Map("RepayOnly")]
    RepayOnly,
}
