using Backpack.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Symbol info
/// </summary>
public record BackpackSymbol
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>baseSymbol</c>"] Base asset
    /// </summary>
    [JsonPropertyName("baseSymbol")]
    public string BaseAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quoteSymbol</c>"] Quote asset
    /// </summary>
    [JsonPropertyName("quoteSymbol")]
    public string QuoteAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>marketType</c>"] Symbol type
    /// </summary>
    [JsonPropertyName("marketType")]
    public SymbolType SymbolType { get; set; }
    /// <summary>
    /// ["<c>filters</c>"] Filters
    /// </summary>
    [JsonPropertyName("filters")]
    public BackpackSymbolFilter Filters { get; set; } = null!;
    /// <summary>
    /// ["<c>imfFunction</c>"] Initial margin factor function
    /// </summary>
    [JsonPropertyName("imfFunction")]
    public BackpackSymbolMarginFunction? ImfFunction { get; set; }
    /// <summary>
    /// ["<c>mmfFunction</c>"] Maintenance margin factor function
    /// </summary>
    [JsonPropertyName("mmfFunction")]
    public BackpackSymbolMarginFunction? MmfFunction { get; set; }
    /// <summary>
    /// ["<c>fundingInterval</c>"] Funding interval in milliseconds
    /// </summary>
    [JsonPropertyName("fundingInterval")]
    public long? FundingInterval { get; set; }
    /// <summary>
    /// ["<c>fundingRateUpperBound</c>"] Funding rate upper bound
    /// </summary>
    [JsonPropertyName("fundingRateUpperBound")]
    public decimal? FundingRateUpperBound { get; set; }
    /// <summary>
    /// ["<c>fundingRateLowerBound</c>"] Funding rate lower bound
    /// </summary>
    [JsonPropertyName("fundingRateLowerBound")]
    public decimal? FundingRateLowerBound { get; set; }
    /// <summary>
    /// ["<c>openInterestLimit</c>"] Open interest limit
    /// </summary>
    [JsonPropertyName("openInterestLimit")]
    public decimal? OpenInterestLimit { get; set; }
    /// <summary>
    /// ["<c>orderBookState</c>"] Order book status
    /// </summary>
    [JsonPropertyName("orderBookState")]
    public OrderBookStatus OrderBookStatus { get; set; }
    /// <summary>
    /// ["<c>createdAt</c>"] Create time
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>visible</c>"] Visible
    /// </summary>
    [JsonPropertyName("visible")]
    public bool Visible { get; set; }
    /// <summary>
    /// ["<c>positionLimitWeight</c>"] Position limit weight
    /// </summary>
    [JsonPropertyName("positionLimitWeight")]
    public decimal? PositionLimitWeight { get; set; }
    /// <summary>
    /// ["<c>rwaMarketType</c>"] Rwa market type
    /// </summary>
    [JsonPropertyName("rwaMarketType")]
    public RwaMarketType? RwaMarketType { get; set; }
}

/// <summary>
/// Filter
/// </summary>
public record BackpackSymbolFilter
{
    /// <summary>
    /// ["<c>price</c>"] Price filter
    /// </summary>
    [JsonPropertyName("price")]
    public BackpackSymbolPriceFilter Price { get; set; } = null!;
    /// <summary>
    /// ["<c>quantity</c>"] Quantity filter
    /// </summary>
    [JsonPropertyName("quantity")]
    public BackpackSymbolQuantityFilter Quantity { get; set; } = null!;
}

/// <summary>
/// Price filter
/// </summary>
public record BackpackSymbolPriceFilter
{
    /// <summary>
    /// ["<c>minPrice</c>"] Min price
    /// </summary>
    [JsonPropertyName("minPrice")]
    public decimal MinPrice { get; set; }
    /// <summary>
    /// ["<c>maxPrice</c>"] Max price
    /// </summary>
    [JsonPropertyName("maxPrice")]
    public decimal? MaxPrice { get; set; }
    /// <summary>
    /// ["<c>tickSize</c>"] Tick quantity
    /// </summary>
    [JsonPropertyName("tickSize")]
    public decimal TickQuantity { get; set; }
    /// <summary>
    /// ["<c>maxMultiplier</c>"] Max multiplier
    /// </summary>
    [JsonPropertyName("maxMultiplier")]
    public decimal? MaxMultiplier { get; set; }
    /// <summary>
    /// ["<c>minMultiplier</c>"] Min multiplier
    /// </summary>
    [JsonPropertyName("minMultiplier")]
    public decimal? MinMultiplier { get; set; }
    /// <summary>
    /// ["<c>maxImpactMultiplier</c>"] Max impact multiplier
    /// </summary>
    [JsonPropertyName("maxImpactMultiplier")]
    public decimal? MaxImpactMultiplier { get; set; }
    /// <summary>
    /// ["<c>minImpactMultiplier</c>"] Min impact multiplier
    /// </summary>
    [JsonPropertyName("minImpactMultiplier")]
    public decimal? MinImpactMultiplier { get; set; }
    /// <summary>
    /// ["<c>meanMarkPriceBand</c>"] Mean mark price band
    /// </summary>
    [JsonPropertyName("meanMarkPriceBand")]
    public BackpackSymbolPriceFilterBand? MeanMarkPriceBand { get; set; }
    /// <summary>
    /// ["<c>meanPremiumBand</c>"] Mean premium band
    /// </summary>
    [JsonPropertyName("meanPremiumBand")]
    public BackpackSymbolPriceFilterMeanBand? MeanPremiumBand { get; set; }
    /// <summary>
    /// ["<c>discoveryBoundBand</c>"] Discovery bound band
    /// </summary>
    [JsonPropertyName("discoveryBoundBand")]
    public BackpackSymbolPriceFilterDiscoveryBand? DiscoveryBoundBand { get; set; }
    /// <summary>
    /// ["<c>borrowEntryFeeMaxMultiplier</c>"] Borrow entry fee max multiplier
    /// </summary>
    [JsonPropertyName("borrowEntryFeeMaxMultiplier")]
    public decimal? BorrowEntryFeeMaxMultiplier { get; set; }
    /// <summary>
    /// ["<c>borrowEntryFeeMinMultiplier</c>"] Borrow entry fee min multiplier
    /// </summary>
    [JsonPropertyName("borrowEntryFeeMinMultiplier")]
    public decimal? BorrowEntryFeeMinMultiplier { get; set; }
    /// <summary>
    /// ["<c>maxPriceUpdateMultiplier</c>"] Max price update multiplier
    /// </summary>
    [JsonPropertyName("maxPriceUpdateMultiplier")]
    public decimal? MaxPriceUpdateMultiplier { get; set; }
    /// <summary>
    /// ["<c>minPriceUpdateMultiplier</c>"] Min price update multiplier
    /// </summary>
    [JsonPropertyName("minPriceUpdateMultiplier")]
    public decimal? MinPriceUpdateMultiplier { get; set; }
    /// <summary>
    /// ["<c>marketOrderMaxSpreadMultiplier</c>"] Market order max spread multiplier
    /// </summary>
    [JsonPropertyName("marketOrderMaxSpreadMultiplier")]
    public decimal? MarketOrderMaxSpreadMultiplier { get; set; }
}

/// <summary>
/// Filter band
/// </summary>
public record BackpackSymbolPriceFilterBand
{
    /// <summary>
    /// ["<c>maxMultiplier</c>"] Max multiplier
    /// </summary>
    [JsonPropertyName("maxMultiplier")]
    public decimal MaxMultiplier { get; set; }
    /// <summary>
    /// ["<c>minMultiplier</c>"] Min multiplier
    /// </summary>
    [JsonPropertyName("minMultiplier")]
    public decimal MinMultiplier { get; set; }
    /// <summary>
    /// ["<c>indexMaxMultiplier</c>"] Index max multiplier
    /// </summary>
    [JsonPropertyName("indexMaxMultiplier")]
    public decimal IndexMaxMultiplier { get; set; }
    /// <summary>
    /// ["<c>indexMinMultiplier</c>"] Index min multiplier
    /// </summary>
    [JsonPropertyName("indexMinMultiplier")]
    public decimal IndexMinMultiplier { get; set; }
}

/// <summary>
/// Filter band
/// </summary>
public record BackpackSymbolPriceFilterMeanBand
{
    /// <summary>
    /// ["<c>tolerancePct</c>"] Tolerance percentage
    /// </summary>
    [JsonPropertyName("tolerancePct")]
    public decimal TolerancePercentage { get; set; }
}

/// <summary>
/// Filter band
/// </summary>
public record BackpackSymbolPriceFilterDiscoveryBand
{
    /// <summary>
    /// ["<c>maxMultiplier</c>"] Max multiplier
    /// </summary>
    [JsonPropertyName("maxMultiplier")]
    public decimal MaxMultiplier { get; set; }
    /// <summary>
    /// ["<c>minMultiplier</c>"] Min multiplier
    /// </summary>
    [JsonPropertyName("minMultiplier")]
    public decimal MinMultiplier { get; set; }
}

/// <summary>
/// Quantity filter
/// </summary>
public record BackpackSymbolQuantityFilter
{
    /// <summary>
    /// ["<c>minQuantity</c>"] Min quantity
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public decimal MinQuantity { get; set; }
    /// <summary>
    /// ["<c>maxQuantity</c>"] Max quantity
    /// </summary>
    [JsonPropertyName("maxQuantity")]
    public decimal? MaxQuantity { get; set; }
    /// <summary>
    /// ["<c>stepSize</c>"] Step quantity
    /// </summary>
    [JsonPropertyName("stepSize")]
    public decimal StepQuantity { get; set; }
}

/// <summary>
/// Initial margin
/// </summary>
public record BackpackSymbolMarginFunction
{
    /// <summary>
    /// ["<c>type</c>"] Type
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>base</c>"] Base
    /// </summary>
    [JsonPropertyName("base")]
    public decimal Base { get; set; }
    /// <summary>
    /// ["<c>factor</c>"] Factor
    /// </summary>
    [JsonPropertyName("factor")]
    public decimal Factor { get; set; }
}
