using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Withdrawal status
/// </summary>
[JsonConverter(typeof(EnumConverter<WithdrawalStatus>))]
public enum WithdrawalStatus
{
    /// <summary>
    /// ["<c>confirmed</c>"] Confirmed
    /// </summary>
    [Map("confirmed")]
    Confirmed,
    /// <summary>
    /// ["<c>ownershipVerificationRequired</c>"] Ownership verification required
    /// </summary>
    [Map("ownershipVerificationRequired")]
    OwnershipVerificationRequired,
    /// <summary>
    /// ["<c>pending</c>"] Pending
    /// </summary>
    [Map("pending")]
    Pending,
    /// <summary>
    /// ["<c>refunded</c>"] Refunded
    /// </summary>
    [Map("refunded")]
    Refunded,
}
