using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Weekly stock trading session
/// </summary>
public record BackpackStockSession
{
    /// <summary>
    /// ["<c>name</c>"] Session name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>description</c>"] Session description
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    /// <summary>
    /// ["<c>startTime</c>"] Local opening time
    /// </summary>
    [JsonPropertyName("startTime")]
    public TimeSpan StartTime { get; set; }
    /// <summary>
    /// ["<c>endTime</c>"] Local closing time
    /// </summary>
    [JsonPropertyName("endTime")]
    public TimeSpan EndTime { get; set; }
    /// <summary>
    /// ["<c>timezone</c>"] Time zone identifier
    /// </summary>
    [JsonPropertyName("timezone")]
    public string TimeZone { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>startWeekday</c>"] First opening day
    /// </summary>
    [JsonPropertyName("startWeekday")]
    public IsoWeekday StartWeekday { get; set; }
    /// <summary>
    /// ["<c>endWeekday</c>"] Last opening day
    /// </summary>
    [JsonPropertyName("endWeekday")]
    public IsoWeekday EndWeekday { get; set; }
}
