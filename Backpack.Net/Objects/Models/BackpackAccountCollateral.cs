using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Margin and collateral summary
/// </summary>
public record BackpackAccountCollateral
{
    /// <summary>
    /// ["<c>assetsValue</c>"] Notional value of all assets
    /// </summary>
    [JsonPropertyName("assetsValue")]
    public decimal AssetsValue { get; set; }
    /// <summary>
    /// ["<c>borrowLiability</c>"] Total notional value of borrows
    /// </summary>
    [JsonPropertyName("borrowLiability")]
    public decimal BorrowLiability { get; set; }
    /// <summary>
    /// ["<c>collateral</c>"] Collateral by asset
    /// </summary>
    [JsonPropertyName("collateral")]
    public BackpackAssetCollateral[] Collateral { get; set; } = [];
    /// <summary>
    /// ["<c>imf</c>"] Initial margin fraction
    /// </summary>
    [JsonPropertyName("imf")]
    public decimal InitialMarginFraction { get; set; }
    /// <summary>
    /// ["<c>unsettledEquity</c>"] Unsettled claim on the liquidity fund
    /// </summary>
    [JsonPropertyName("unsettledEquity")]
    public decimal UnsettledEquity { get; set; }
    /// <summary>
    /// ["<c>liabilitiesValue</c>"] Notional value of liabilities
    /// </summary>
    [JsonPropertyName("liabilitiesValue")]
    public decimal LiabilitiesValue { get; set; }
    /// <summary>
    /// ["<c>marginFraction</c>"] Current margin fraction
    /// </summary>
    [JsonPropertyName("marginFraction")]
    public decimal? MarginFraction { get; set; }
    /// <summary>
    /// ["<c>mmf</c>"] Maintenance margin fraction
    /// </summary>
    [JsonPropertyName("mmf")]
    public decimal MaintenanceMarginFraction { get; set; }
    /// <summary>
    /// ["<c>netEquity</c>"] Net equity
    /// </summary>
    [JsonPropertyName("netEquity")]
    public decimal NetEquity { get; set; }
    /// <summary>
    /// ["<c>netEquityAvailable</c>"] Available net equity
    /// </summary>
    [JsonPropertyName("netEquityAvailable")]
    public decimal AvailableNetEquity { get; set; }
    /// <summary>
    /// ["<c>netEquityLocked</c>"] Locked net equity
    /// </summary>
    [JsonPropertyName("netEquityLocked")]
    public decimal LockedNetEquity { get; set; }
    /// <summary>
    /// ["<c>netExposureFutures</c>"] Exposure from futures positions and open orders
    /// </summary>
    [JsonPropertyName("netExposureFutures")]
    public decimal NetFuturesExposure { get; set; }
    /// <summary>
    /// ["<c>pnlUnrealized</c>"] Unrealized profit and loss
    /// </summary>
    [JsonPropertyName("pnlUnrealized")]
    public decimal UnrealizedPnl { get; set; }
}

/// <summary>
/// Collateral for a single asset
/// </summary>
public record BackpackAssetCollateral
{
    /// <summary>
    /// ["<c>symbol</c>"] Asset symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>assetMarkPrice</c>"] Mark price of the asset
    /// </summary>
    [JsonPropertyName("assetMarkPrice")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>totalQuantity</c>"] Total quantity
    /// </summary>
    [JsonPropertyName("totalQuantity")]
    public decimal TotalQuantity { get; set; }
    /// <summary>
    /// ["<c>balanceNotional</c>"] Value of the balance in USDC
    /// </summary>
    [JsonPropertyName("balanceNotional")]
    public decimal BalanceNotional { get; set; }
    /// <summary>
    /// ["<c>collateralWeight</c>"] Collateral weight
    /// </summary>
    [JsonPropertyName("collateralWeight")]
    public decimal CollateralWeight { get; set; }
    /// <summary>
    /// ["<c>collateralValue</c>"] Value after applying the collateral weight
    /// </summary>
    [JsonPropertyName("collateralValue")]
    public decimal CollateralValue { get; set; }
    /// <summary>
    /// ["<c>openOrderQuantity</c>"] Quantity in open orders
    /// </summary>
    [JsonPropertyName("openOrderQuantity")]
    public decimal OpenOrderQuantity { get; set; }
    /// <summary>
    /// ["<c>lendQuantity</c>"] Quantity lent
    /// </summary>
    [JsonPropertyName("lendQuantity")]
    public decimal LendQuantity { get; set; }
    /// <summary>
    /// ["<c>availableQuantity</c>"] Available quantity
    /// </summary>
    [JsonPropertyName("availableQuantity")]
    public decimal AvailableQuantity { get; set; }
    /// <summary>
    /// ["<c>estLiquidationPrice</c>"] Estimated liquidation price. Backpack reports zero when no estimate exists
    /// </summary>
    [JsonPropertyName("estLiquidationPrice")]
    public decimal? EstimatedLiquidationPrice { get; set; }
}
