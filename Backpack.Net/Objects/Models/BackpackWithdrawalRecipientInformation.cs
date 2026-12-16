using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Withdrawal recipient information for travel rule reporting
/// </summary>
public record BackpackWithdrawalRecipientInformation
{
    /// <summary>
    /// ["<c>withdrawal_address_id</c>"] Withdrawal address book entry ID
    /// </summary>
    [JsonPropertyName("withdrawal_address_id")]
    public int WithdrawalAddressId { get; set; }
    /// <summary>
    /// ["<c>withdrawal_purpose</c>"] Purpose of the withdrawal
    /// </summary>
    [JsonPropertyName("withdrawal_purpose")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WithdrawalPurpose { get; set; }
    /// <summary>
    /// ["<c>sanctions_representation</c>"] Sanctions representation supplied by the requester
    /// </summary>
    [JsonPropertyName("sanctions_representation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SanctionsRepresentation { get; set; }

    /// <summary>
    /// Create recipient information for an address book entry
    /// </summary>
    public BackpackWithdrawalRecipientInformation(int withdrawalAddressId)
    {
        WithdrawalAddressId = withdrawalAddressId;
    }
}
