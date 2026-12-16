using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Open position
/// </summary>
public record BackpackPosition
{
    /// <summary>
    /// ["<c>breakEvenPrice</c>"] Break-even price
    /// </summary>
    [JsonPropertyName("breakEvenPrice")]
    public decimal BreakEvenPrice { get; set; }
    /// <summary>
    /// ["<c>entryPrice</c>"] Entry price
    /// </summary>
    [JsonPropertyName("entryPrice")]
    public decimal EntryPrice { get; set; }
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
    /// ["<c>markPrice</c>"] Mark price
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }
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
    /// ["<c>netCost</c>"] Net entry cost, positive for long positions and negative for short positions
    /// </summary>
    [JsonPropertyName("netCost")]
    public decimal NetCost { get; set; }
    /// <summary>
    /// ["<c>netQuantity</c>"] Net quantity, positive for long positions and negative for short positions
    /// </summary>
    [JsonPropertyName("netQuantity")]
    public decimal NetQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureQuantity</c>"] Exposure quantity including worst-case open orders
    /// </summary>
    [JsonPropertyName("netExposureQuantity")]
    public decimal NetExposureQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureNotional</c>"] Notional exposure including worst-case open orders
    /// </summary>
    [JsonPropertyName("netExposureNotional")]
    public decimal NetExposureNotional { get; set; }
    /// <summary>
    /// ["<c>pnlRealized</c>"] Realized profit and loss since opening
    /// </summary>
    [JsonPropertyName("pnlRealized")]
    public decimal RealizedPnl { get; set; }
    /// <summary>
    /// ["<c>pnlUnrealized</c>"] Unrealized profit and loss
    /// </summary>
    [JsonPropertyName("pnlUnrealized")]
    public decimal UnrealizedPnl { get; set; }
    /// <summary>
    /// ["<c>cumulativeFundingPayment</c>"] Cumulative funding payment
    /// </summary>
    [JsonPropertyName("cumulativeFundingPayment")]
    public decimal CumulativeFundingPayment { get; set; }
    /// <summary>
    /// ["<c>subaccountId</c>"] Subaccount ID
    /// </summary>
    [JsonPropertyName("subaccountId")]
    public int? SubAccountId { get; set; }
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>userId</c>"] User ID
    /// </summary>
    [JsonPropertyName("userId")]
    public int UserId { get; set; }
    /// <summary>
    /// ["<c>positionId</c>"] Position ID
    /// </summary>
    [JsonPropertyName("positionId")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>cumulativeInterest</c>"] Cumulative interest, deprecated by Backpack and always zero
    /// </summary>
    [JsonPropertyName("cumulativeInterest")]
    public decimal CumulativeInterest { get; set; }
}
