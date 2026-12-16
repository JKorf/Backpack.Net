using Backpack.Net.Enums;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Collateral parameters for an asset
/// </summary>
public record BackpackCollateral
{
    /// <summary>
    /// ["<c>symbol</c>"] Collateral asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>imfFunction</c>"] Initial margin function
    /// </summary>
    [JsonPropertyName("imfFunction")]
    public BackpackSymbolMarginFunction ImfFunction { get; set; } = null!;
    /// <summary>
    /// ["<c>mmfFunction</c>"] Maintenance margin function
    /// </summary>
    [JsonPropertyName("mmfFunction")]
    public BackpackSymbolMarginFunction MmfFunction { get; set; } = null!;
    /// <summary>
    /// ["<c>haircutFunction</c>"] Collateral haircut calculation
    /// </summary>
    [JsonPropertyName("haircutFunction")]
    public BackpackHaircutFunction HaircutFunction { get; set; } = null!;
}

/// <summary>
/// Collateral valuation function
/// </summary>
public record BackpackHaircutFunction
{
    /// <summary>
    /// ["<c>weight</c>"] Collateral weight
    /// </summary>
    [JsonPropertyName("weight")]
    public decimal Weight { get; set; }
    /// <summary>
    /// ["<c>kind</c>"] Haircut curve
    /// </summary>
    [JsonPropertyName("kind")]
    public BackpackHaircutCurve Curve { get; set; } = null!;
}

/// <summary>
/// Parameters for the collateral haircut curve
/// </summary>
public record BackpackHaircutCurve
{
    /// <summary>
    /// ["<c>type</c>"] Curve type
    /// </summary>
    [JsonPropertyName("type")]
    public CollateralFunctionType Type { get; set; }
    /// <summary>
    /// ["<c>base</c>"] Base value for the inverse square root curve
    /// </summary>
    [JsonPropertyName("base")]
    public decimal? Base { get; set; }
    /// <summary>
    /// ["<c>positiveCurvePenalty</c>"] Penalty for the inverse square root curve
    /// </summary>
    [JsonPropertyName("positiveCurvePenalty")]
    public decimal? PositiveCurvePenalty { get; set; }
}
