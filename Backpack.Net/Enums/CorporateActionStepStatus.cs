using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Progress of a corporate action step
/// </summary>
[JsonConverter(typeof(EnumConverter<CorporateActionStepStatus>))]
public enum CorporateActionStepStatus
{
    /// <summary>
    /// ["<c>Scheduled</c>"] Scheduled
    /// </summary>
    [Map("Scheduled")]
    Scheduled,
    /// <summary>
    /// ["<c>InProgress</c>"] In progress
    /// </summary>
    [Map("InProgress")]
    InProgress,
    /// <summary>
    /// ["<c>Overdue</c>"] Overdue
    /// </summary>
    [Map("Overdue")]
    Overdue,
    /// <summary>
    /// ["<c>Done</c>"] Done
    /// </summary>
    [Map("Done")]
    Done,
}
