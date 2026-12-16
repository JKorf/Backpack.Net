using Backpack.Net.Enums;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Order capacity for a symbol and side
/// </summary>
public record BackpackMaxOrderQuantity
{
    /// <summary>
    /// ["<c>symbol</c>"] Trading symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>side</c>"] Order side
    /// </summary>
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>maxOrderQuantity</c>"] Maximum order quantity
    /// </summary>
    [JsonPropertyName("maxOrderQuantity")]
    public decimal MaxOrderQuantity { get; set; }
    /// <summary>
    /// ["<c>price</c>"] Limit price, absent for market orders
    /// </summary>
    [JsonPropertyName("price")]
    public decimal? Price { get; set; }
    /// <summary>
    /// ["<c>reduceOnly</c>"] Whether the order can only reduce a position
    /// </summary>
    [JsonPropertyName("reduceOnly")]
    public bool? ReduceOnly { get; set; }
    /// <summary>
    /// ["<c>autoBorrowRepay</c>"] Whether automatic repayment was requested
    /// </summary>
    [JsonPropertyName("autoBorrowRepay")]
    public bool? AutoBorrowRepay { get; set; }
    /// <summary>
    /// ["<c>autoBorrow</c>"] Whether automatic borrowing was requested
    /// </summary>
    [JsonPropertyName("autoBorrow")]
    public bool? AutoBorrow { get; set; }
    /// <summary>
    /// ["<c>autoLendRedeem</c>"] Whether automatic redemption of lent assets was requested
    /// </summary>
    [JsonPropertyName("autoLendRedeem")]
    public bool? AutoLendRedeem { get; set; }
}
