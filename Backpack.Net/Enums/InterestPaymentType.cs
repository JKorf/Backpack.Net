using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Interest payment type
/// </summary>
[JsonConverter(typeof(EnumConverter<InterestPaymentType>))]
public enum InterestPaymentType
{
    /// <summary>
    /// ["<c>EntryFee</c>"] Entry fee
    /// </summary>
    [Map("EntryFee")]
    EntryFee,
    /// <summary>
    /// ["<c>Borrow</c>"] Borrow interest
    /// </summary>
    [Map("Borrow")]
    Borrow,
    /// <summary>
    /// ["<c>Lend</c>"] Lending interest
    /// </summary>
    [Map("Lend")]
    Lend
}
