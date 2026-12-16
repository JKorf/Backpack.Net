using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Deposit status
/// </summary>
[JsonConverter(typeof(EnumConverter<DepositStatus>))]
public enum DepositStatus
{
    /// <summary>
    /// ["<c>cancelled</c>"] Cancelled
    /// </summary>
    [Map("cancelled")]
    Cancelled,
    /// <summary>
    /// ["<c>confirmed</c>"] Confirmed
    /// </summary>
    [Map("confirmed")]
    Confirmed,
    /// <summary>
    /// ["<c>declined</c>"] Declined
    /// </summary>
    [Map("declined")]
    Declined,
    /// <summary>
    /// ["<c>expired</c>"] Expired
    /// </summary>
    [Map("expired")]
    Expired,
    /// <summary>
    /// ["<c>initiated</c>"] Initiated
    /// </summary>
    [Map("initiated")]
    Initiated,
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
    /// <summary>
    /// ["<c>senderVerificationRequired</c>"] Sender verification required
    /// </summary>
    [Map("senderVerificationRequired")]
    SenderVerificationRequired,
}
