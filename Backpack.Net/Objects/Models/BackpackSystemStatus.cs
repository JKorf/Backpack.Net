using Backpack.Net.Enums;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Exchange availability
/// </summary>
public record BackpackSystemStatus
{
    /// <summary>
    /// ["<c>status</c>"] Operating status
    /// </summary>
    [JsonPropertyName("status")]
    public SystemStatus Status { get; set; }
    /// <summary>
    /// ["<c>message</c>"] Status message
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
