using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Source of interest payments
/// </summary>
[JsonConverter(typeof(EnumConverter<InterestPaymentSource>))]
public enum InterestPaymentSource
{
    /// <summary>
    /// ["<c>BorrowLend</c>"] Borrow and lend positions
    /// </summary>
    [Map("BorrowLend")]
    BorrowLend
}
