using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Full or partial stock trading holiday
/// </summary>
public record BackpackStockHoliday
{
    /// <summary>
    /// ["<c>market</c>"] Trading calendar identifier
    /// </summary>
    [JsonPropertyName("market")]
    public string Market { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>name</c>"] Holiday name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>date</c>"] Local calendar date
    /// </summary>
    [JsonPropertyName("date")]
    public DateTime Date { get; set; }
    /// <summary>
    /// ["<c>startTime</c>"] Local start of a partial closure
    /// </summary>
    [JsonPropertyName("startTime")]
    public TimeSpan? StartTime { get; set; }
    /// <summary>
    /// ["<c>endTime</c>"] Local end of a partial closure
    /// </summary>
    [JsonPropertyName("endTime")]
    public TimeSpan? EndTime { get; set; }
    /// <summary>
    /// ["<c>timezone</c>"] Time zone identifier
    /// </summary>
    [JsonPropertyName("timezone")]
    public string TimeZone { get; set; } = string.Empty;
}
