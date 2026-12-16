using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Annual percentage yields
/// </summary>
public record BackpackApyRates
{
    /// <summary>
    /// ["<c>borrowLend</c>"] Borrow and lend rates by asset
    /// </summary>
    [JsonPropertyName("borrowLend")]
    public BackpackBorrowLendRate[] BorrowLend { get; set; } = [];
    /// <summary>
    /// ["<c>staking</c>"] Staking rates by asset
    /// </summary>
    [JsonPropertyName("staking")]
    public BackpackStakingRate[] Staking { get; set; } = [];
}

/// <summary>
/// Annual borrow and lend rates
/// </summary>
public record BackpackBorrowLendRate
{
    /// <summary>
    /// ["<c>symbol</c>"] Pool asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>borrowRate</c>"] Borrow rate
    /// </summary>
    [JsonPropertyName("borrowRate")]
    public decimal BorrowRate { get; set; }
    /// <summary>
    /// ["<c>lendRate</c>"] Lend rate
    /// </summary>
    [JsonPropertyName("lendRate")]
    public decimal LendRate { get; set; }
}

/// <summary>
/// Annual staking yield
/// </summary>
public record BackpackStakingRate
{
    /// <summary>
    /// ["<c>symbol</c>"] Staked asset
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>dilutionFactor</c>"] Dilution factor
    /// </summary>
    [JsonPropertyName("dilutionFactor")]
    public decimal DilutionFactor { get; set; }
    /// <summary>
    /// ["<c>stakingRate</c>"] Staking rate
    /// </summary>
    [JsonPropertyName("stakingRate")]
    public decimal StakingRate { get; set; }
}
