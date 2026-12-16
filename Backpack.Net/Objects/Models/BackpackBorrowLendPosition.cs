using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Open borrow or lend position
/// </summary>
public record BackpackBorrowLendPosition
{
    /// <summary>
    /// ["<c>id</c>"] Position ID
    /// </summary>
    [JsonPropertyName("id")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>symbol</c>"] Asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>netQuantity</c>"] Net quantity, positive for long positions and negative for short positions
    /// </summary>
    [JsonPropertyName("netQuantity")]
    public decimal NetQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureQuantity</c>"] Net exposure quantity, zero for lends
    /// </summary>
    [JsonPropertyName("netExposureQuantity")]
    public decimal NetExposureQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureNotional</c>"] Notional value of the exposure
    /// </summary>
    [JsonPropertyName("netExposureNotional")]
    public decimal NetExposureNotional { get; set; }
    /// <summary>
    /// ["<c>markPrice</c>"] Asset mark price
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }
    /// <summary>
    /// ["<c>estLiquidationPrice</c>"] Estimated liquidation price
    /// </summary>
    [JsonPropertyName("estLiquidationPrice")]
    public decimal? EstimatedLiquidationPrice { get; set; }
    /// <summary>
    /// ["<c>imf</c>"] Initial margin fraction
    /// </summary>
    [JsonPropertyName("imf")]
    public decimal Imf { get; set; }
    /// <summary>
    /// ["<c>imfFunction</c>"] Initial margin function
    /// </summary>
    [JsonPropertyName("imfFunction")]
    public BackpackSymbolMarginFunction ImfFunction { get; set; } = null!;
    /// <summary>
    /// ["<c>mmf</c>"] Maintenance margin fraction
    /// </summary>
    [JsonPropertyName("mmf")]
    public decimal Mmf { get; set; }
    /// <summary>
    /// ["<c>mmfFunction</c>"] Maintenance margin function
    /// </summary>
    [JsonPropertyName("mmfFunction")]
    public BackpackSymbolMarginFunction MmfFunction { get; set; } = null!;
    /// <summary>
    /// ["<c>cumulativeInterest</c>"] Cumulative interest paid or received
    /// </summary>
    [JsonPropertyName("cumulativeInterest")]
    public decimal CumulativeInterest { get; set; }
}
