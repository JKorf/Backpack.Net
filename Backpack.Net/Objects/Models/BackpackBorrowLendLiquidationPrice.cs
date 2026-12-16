using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Estimated prices for a proposed borrow or lend
/// </summary>
public record BackpackBorrowLendLiquidationPrice
{
    /// <summary>
    /// ["<c>liquidationPrice</c>"] Estimated liquidation price
    /// </summary>
    [JsonPropertyName("liquidationPrice")]
    public decimal? LiquidationPrice { get; set; }
    /// <summary>
    /// ["<c>markPrice</c>"] Asset mark price
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }
}
