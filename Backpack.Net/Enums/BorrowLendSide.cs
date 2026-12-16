using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Borrow or lend side
/// </summary>
[JsonConverter(typeof(EnumConverter<BorrowLendSide>))]
public enum BorrowLendSide
{
    /// <summary>
    /// ["<c>Borrow</c>"] Borrow
    /// </summary>
    [Map("Borrow")]
    Borrow,
    /// <summary>
    /// ["<c>Lend</c>"] Lend
    /// </summary>
    [Map("Lend")]
    Lend
}
