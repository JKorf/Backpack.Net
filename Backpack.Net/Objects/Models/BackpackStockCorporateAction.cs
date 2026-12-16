using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Scheduled corporate action for a listed stock
/// </summary>
public record BackpackStockCorporateAction
{
    /// <summary>
    /// ["<c>symbol</c>"] Stock symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>kind</c>"] Action type
    /// </summary>
    [JsonPropertyName("kind")]
    public CorporateActionType Type { get; set; }
    /// <summary>
    /// ["<c>ratio</c>"] Share conversion ratio
    /// </summary>
    [JsonPropertyName("ratio")]
    public BackpackCorporateActionRatio? Ratio { get; set; }
    /// <summary>
    /// ["<c>cashPerShare</c>"] Dividend per share
    /// </summary>
    [JsonPropertyName("cashPerShare")]
    public decimal? CashPerShare { get; set; }
    /// <summary>
    /// ["<c>currency</c>"] Dividend payment asset
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Asset { get; set; }
    /// <summary>
    /// ["<c>exDate</c>"] Ex-dividend date
    /// </summary>
    [JsonPropertyName("exDate")]
    public DateTime? ExDate { get; set; }
    /// <summary>
    /// ["<c>recordDate</c>"] Record date
    /// </summary>
    [JsonPropertyName("recordDate")]
    public DateTime? RecordDate { get; set; }
    /// <summary>
    /// ["<c>payDate</c>"] Payment date
    /// </summary>
    [JsonPropertyName("payDate")]
    public DateTime? PayDate { get; set; }
    /// <summary>
    /// ["<c>effectiveDate</c>"] Effective date
    /// </summary>
    [JsonPropertyName("effectiveDate")]
    public DateTime? EffectiveDate { get; set; }
    /// <summary>
    /// ["<c>entitlementCutoff</c>"] Ownership cutoff or start of trading suspension
    /// </summary>
    [JsonPropertyName("entitlementCutoff")]
    public DateTime? EntitlementCutoff { get; set; }
    /// <summary>
    /// ["<c>steps</c>"] Scheduled operations
    /// </summary>
    [JsonPropertyName("steps")]
    public BackpackCorporateActionStep[] Steps { get; set; } = [];
    /// <summary>
    /// ["<c>dueBy</c>"] Completion deadline
    /// </summary>
    [JsonPropertyName("dueBy")]
    public DateTime? DueBy { get; set; }
    /// <summary>
    /// ["<c>completedAt</c>"] Time all steps were completed
    /// </summary>
    [JsonPropertyName("completedAt")]
    public DateTime? CompletionTime { get; set; }
    /// <summary>
    /// ["<c>multiplierFactor</c>"] Token multiplier adjustment
    /// </summary>
    [JsonPropertyName("multiplierFactor")]
    public decimal? MultiplierFactor { get; set; }
    /// <summary>
    /// ["<c>bookTimes</c>"] Order book schedule during a split
    /// </summary>
    [JsonPropertyName("bookTimes")]
    public BackpackCorporateActionBookTimes? BookTimes { get; set; }
    /// <summary>
    /// ["<c>markets</c>"] Quantity changes by symbol
    /// </summary>
    [JsonPropertyName("markets")]
    public BackpackCorporateActionSymbolChange[] Symbols { get; set; } = [];
}

/// <summary>
/// Share conversion ratio
/// </summary>
public record BackpackCorporateActionRatio
{
    /// <summary>
    /// ["<c>to</c>"] New share quantity
    /// </summary>
    [JsonPropertyName("to")]
    public decimal To { get; set; }
    /// <summary>
    /// ["<c>from</c>"] Original share quantity
    /// </summary>
    [JsonPropertyName("from")]
    public decimal From { get; set; }
}

/// <summary>
/// Scheduled operation for a corporate action
/// </summary>
public record BackpackCorporateActionStep
{
    /// <summary>
    /// ["<c>step</c>"] Operation
    /// </summary>
    [JsonPropertyName("step")]
    public CorporateActionStep Step { get; set; }
    /// <summary>
    /// ["<c>state</c>"] Operation status
    /// </summary>
    [JsonPropertyName("state")]
    public CorporateActionStepStatus Status { get; set; }
    /// <summary>
    /// ["<c>startsAt</c>"] Scheduled start time
    /// </summary>
    [JsonPropertyName("startsAt")]
    public DateTime StartTime { get; set; }
    /// <summary>
    /// ["<c>dueBy</c>"] Completion deadline
    /// </summary>
    [JsonPropertyName("dueBy")]
    public DateTime DueBy { get; set; }
    /// <summary>
    /// ["<c>completedAt</c>"] Actual completion time
    /// </summary>
    [JsonPropertyName("completedAt")]
    public DateTime? CompletionTime { get; set; }
    /// <summary>
    /// ["<c>transaction</c>"] Network transaction identifier
    /// </summary>
    [JsonPropertyName("transaction")]
    public string? Transaction { get; set; }
}

/// <summary>
/// Order book schedule for a split
/// </summary>
public record BackpackCorporateActionBookTimes
{
    /// <summary>
    /// ["<c>closesAt</c>"] Order book closure time
    /// </summary>
    [JsonPropertyName("closesAt")]
    public DateTime CloseTime { get; set; }
    /// <summary>
    /// ["<c>postOnlyAt</c>"] Earliest time for post-only orders
    /// </summary>
    [JsonPropertyName("postOnlyAt")]
    public DateTime PostOnlyTime { get; set; }
    /// <summary>
    /// ["<c>opensAt</c>"] Earliest time for regular trading
    /// </summary>
    [JsonPropertyName("opensAt")]
    public DateTime OpenTime { get; set; }
}

/// <summary>
/// Order limits affected by a stock split
/// </summary>
public record BackpackCorporateActionSymbolChange
{
    /// <summary>
    /// ["<c>symbol</c>"] Trading symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>closesPositions</c>"] Whether open positions are closed
    /// </summary>
    [JsonPropertyName("closesPositions")]
    public bool ClosesPositions { get; set; }
    /// <summary>
    /// ["<c>minQuantity</c>"] Minimum order quantity change
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public BackpackCorporateActionQuantityChange MinimumQuantity { get; set; } = null!;
    /// <summary>
    /// ["<c>stepSize</c>"] Quantity increment change
    /// </summary>
    [JsonPropertyName("stepSize")]
    public BackpackCorporateActionQuantityChange StepQuantity { get; set; } = null!;
    /// <summary>
    /// ["<c>maxQuantity</c>"] Maximum order quantity change
    /// </summary>
    [JsonPropertyName("maxQuantity")]
    public BackpackCorporateActionQuantityChange? MaximumQuantity { get; set; }
}

/// <summary>
/// Quantity limit before and after a split
/// </summary>
public record BackpackCorporateActionQuantityChange
{
    /// <summary>
    /// ["<c>before</c>"] Quantity before the split
    /// </summary>
    [JsonPropertyName("before")]
    public decimal Before { get; set; }
    /// <summary>
    /// ["<c>after</c>"] Quantity after the split
    /// </summary>
    [JsonPropertyName("after")]
    public decimal After { get; set; }
}
