using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Exchange operating status
/// </summary>
[JsonConverter(typeof(EnumConverter<SystemStatus>))]
public enum SystemStatus
{
    /// <summary>
    /// ["<c>Ok</c>"] Operating normally
    /// </summary>
    [Map("Ok")]
    Ok,
    /// <summary>
    /// ["<c>Maintenance</c>"] Maintenance
    /// </summary>
    [Map("Maintenance")]
    Maintenance,
}
