using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Borrow or lend event type
/// </summary>
[JsonConverter(typeof(EnumConverter<BorrowLendEventType>))]
public enum BorrowLendEventType
{
    /// <summary>
    /// ["<c>Borrow</c>"] Borrow
    /// </summary>
    [Map("Borrow")]
    Borrow,
    /// <summary>
    /// ["<c>BorrowRepay</c>"] Repay a borrow
    /// </summary>
    [Map("BorrowRepay")]
    BorrowRepay,
    /// <summary>
    /// ["<c>Lend</c>"] Lend
    /// </summary>
    [Map("Lend")]
    Lend,
    /// <summary>
    /// ["<c>LendRedeem</c>"] Redeem a lend
    /// </summary>
    [Map("LendRedeem")]
    LendRedeem
}
