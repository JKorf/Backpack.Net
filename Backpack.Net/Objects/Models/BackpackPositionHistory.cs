using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Position history entry
/// </summary>
public record BackpackPositionHistory
{
    /// <summary>
    /// ["<c>id</c>"] Position ID
    /// </summary>
    [JsonPropertyName("id")]
    public string PositionId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>netQuantity</c>"] Net position quantity
    /// </summary>
    [JsonPropertyName("netQuantity")]
    public decimal NetQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureQuantity</c>"] Net exposure quantity
    /// </summary>
    [JsonPropertyName("netExposureQuantity")]
    public decimal NetExposureQuantity { get; set; }
    /// <summary>
    /// ["<c>netExposureNotional</c>"] Notional value of the net exposure
    /// </summary>
    [JsonPropertyName("netExposureNotional")]
    public decimal NetExposureNotional { get; set; }
    /// <summary>
    /// ["<c>netCost</c>"] Net entry cost
    /// </summary>
    [JsonPropertyName("netCost")]
    public decimal NetCost { get; set; }
    /// <summary>
    /// ["<c>markPrice</c>"] Mark price
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }
    /// <summary>
    /// ["<c>entryPrice</c>"] Entry price
    /// </summary>
    [JsonPropertyName("entryPrice")]
    public decimal EntryPrice { get; set; }
    /// <summary>
    /// ["<c>cumulativePnlRealized</c>"] Cumulative realized profit and loss
    /// </summary>
    [JsonPropertyName("cumulativePnlRealized")]
    public decimal CumulativeRealizedPnl { get; set; }
    /// <summary>
    /// ["<c>unrealizedPnl</c>"] Unrealized profit and loss
    /// </summary>
    [JsonPropertyName("unrealizedPnl")]
    public decimal UnrealizedPnl { get; set; }
    /// <summary>
    /// ["<c>fundingQuantity</c>"] Funding quantity
    /// </summary>
    [JsonPropertyName("fundingQuantity")]
    public decimal FundingQuantity { get; set; }
    /// <summary>
    /// ["<c>interest</c>"] Interest
    /// </summary>
    [JsonPropertyName("interest")]
    public decimal Interest { get; set; }
    /// <summary>
    /// ["<c>liquidated</c>"] Liquidated quantity
    /// </summary>
    [JsonPropertyName("liquidated")]
    public decimal LiquidatedQuantity { get; set; }
    /// <summary>
    /// ["<c>imf</c>"] Initial margin fraction
    /// </summary>
    [JsonPropertyName("imf")]
    public decimal Imf { get; set; }
    /// <summary>
    /// ["<c>fees</c>"] Total trading fees paid
    /// </summary>
    [JsonPropertyName("fees")]
    public decimal Fees { get; set; }
    /// <summary>
    /// ["<c>state</c>"] Position state
    /// </summary>
    [JsonPropertyName("state")]
    public PositionState State { get; set; }
    /// <summary>
    /// ["<c>closedVolume</c>"] Closed volume
    /// </summary>
    [JsonPropertyName("closedVolume")]
    public decimal ClosedVolume { get; set; }
    /// <summary>
    /// ["<c>liquidationFees</c>"] Total liquidation fees paid
    /// </summary>
    [JsonPropertyName("liquidationFees")]
    public decimal LiquidationFees { get; set; }
    /// <summary>
    /// ["<c>closingPrice</c>"] Closing price
    /// </summary>
    [JsonPropertyName("closingPrice")]
    public decimal? ClosingPrice { get; set; }
    /// <summary>
    /// ["<c>accountLeverage</c>"] Account leverage
    /// </summary>
    [JsonPropertyName("accountLeverage")]
    public decimal? AccountLeverage { get; set; }
    /// <summary>
    /// ["<c>openedAt</c>"] Time the position opened
    /// </summary>
    [JsonPropertyName("openedAt")]
    public DateTime? OpenedAt { get; set; }
    /// <summary>
    /// ["<c>closedAt</c>"] Time the position closed
    /// </summary>
    [JsonPropertyName("closedAt")]
    public DateTime? ClosedAt { get; set; }
}
