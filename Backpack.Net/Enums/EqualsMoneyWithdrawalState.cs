using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Fiat withdrawal status at Equals Money
/// </summary>
[JsonConverter(typeof(EnumConverter<EqualsMoneyWithdrawalState>))]
public enum EqualsMoneyWithdrawalState
{
    /// <summary>
    /// ["<c>initialized</c>"] Initialized
    /// </summary>
    [Map("initialized")]
    Initialized,
    /// <summary>
    /// ["<c>pending</c>"] Pending
    /// </summary>
    [Map("pending")]
    Pending,
    /// <summary>
    /// ["<c>fulfilling</c>"] Fulfilling
    /// </summary>
    [Map("fulfilling")]
    Fulfilling,
    /// <summary>
    /// ["<c>processing</c>"] Processing
    /// </summary>
    [Map("processing")]
    Processing,
    /// <summary>
    /// ["<c>complete</c>"] Complete
    /// </summary>
    [Map("complete")]
    Complete,
    /// <summary>
    /// ["<c>declined</c>"] Declined
    /// </summary>
    [Map("declined")]
    Declined,
    /// <summary>
    /// ["<c>cancelled</c>"] Cancelled
    /// </summary>
    [Map("cancelled")]
    Cancelled,
    /// <summary>
    /// ["<c>review</c>"] Review
    /// </summary>
    [Map("review")]
    Review,
    /// <summary>
    /// ["<c>awaitingDocuments</c>"] Awaiting documents
    /// </summary>
    [Map("awaitingDocuments")]
    AwaitingDocuments,
    /// <summary>
    /// ["<c>awaitingComplianceQuestions</c>"] Awaiting compliance questions
    /// </summary>
    [Map("awaitingComplianceQuestions")]
    AwaitingComplianceQuestions,
    /// <summary>
    /// ["<c>refundedInternal</c>"] Refunded internally
    /// </summary>
    [Map("refundedInternal")]
    RefundedInternal,
    /// <summary>
    /// ["<c>refundedExternal</c>"] Refunded externally
    /// </summary>
    [Map("refundedExternal")]
    RefundedExternal,
}
