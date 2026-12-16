using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Listed security
/// </summary>
public record BackpackSecurity
{
    /// <summary>
    /// ["<c>asset</c>"] Asset symbol
    /// </summary>
    [JsonPropertyName("asset")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>name</c>"] Security name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>cusip</c>"] CUSIP identifier
    /// </summary>
    [JsonPropertyName("cusip")]
    public string? Cusip { get; set; }
    /// <summary>
    /// ["<c>sessions</c>"] Trading sessions and order limits
    /// </summary>
    [JsonPropertyName("sessions")]
    public BackpackSecuritySession[] Sessions { get; set; } = [];
}

/// <summary>
/// Trading limits for a security during a session
/// </summary>
public record BackpackSecuritySession
{
    /// <summary>
    /// ["<c>name</c>"] Session name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>minQuantity</c>"] Minimum order quantity
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public decimal MinimumQuantity { get; set; }
    /// <summary>
    /// ["<c>maxQuantity</c>"] Maximum order quantity
    /// </summary>
    [JsonPropertyName("maxQuantity")]
    public decimal? MaximumQuantity { get; set; }
    /// <summary>
    /// ["<c>stepSize</c>"] Quantity increment
    /// </summary>
    [JsonPropertyName("stepSize")]
    public decimal StepQuantity { get; set; }
}
