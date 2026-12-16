using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// ISO 8601 day of the week
/// </summary>
[JsonConverter(typeof(EnumConverter<IsoWeekday>))]
public enum IsoWeekday
{
    /// <summary>
    /// ["<c>1</c>"] Monday
    /// </summary>
    [Map("1")]
    Monday = 1,
    /// <summary>
    /// ["<c>2</c>"] Tuesday
    /// </summary>
    [Map("2")]
    Tuesday = 2,
    /// <summary>
    /// ["<c>3</c>"] Wednesday
    /// </summary>
    [Map("3")]
    Wednesday = 3,
    /// <summary>
    /// ["<c>4</c>"] Thursday
    /// </summary>
    [Map("4")]
    Thursday = 4,
    /// <summary>
    /// ["<c>5</c>"] Friday
    /// </summary>
    [Map("5")]
    Friday = 5,
    /// <summary>
    /// ["<c>6</c>"] Saturday
    /// </summary>
    [Map("6")]
    Saturday = 6,
    /// <summary>
    /// ["<c>7</c>"] Sunday
    /// </summary>
    [Map("7")]
    Sunday = 7,
}
