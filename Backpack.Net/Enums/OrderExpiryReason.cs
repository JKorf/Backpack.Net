using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Enums;

/// <summary>
/// Reason an order expired
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderExpiryReason>))]
public enum OrderExpiryReason
{
    /// <summary>
    /// ["<c>AccountTradingSuspended</c>"] Account trading suspended
    /// </summary>
    [Map("AccountTradingSuspended")]
    AccountTradingSuspended,
    /// <summary>
    /// ["<c>BorrowRequiresLendRedeem</c>"] Borrow requires lend redeem
    /// </summary>
    [Map("BorrowRequiresLendRedeem")]
    BorrowRequiresLendRedeem,
    /// <summary>
    /// ["<c>FillOrKill</c>"] Fill or kill
    /// </summary>
    [Map("FillOrKill")]
    FillOrKill,
    /// <summary>
    /// ["<c>InsufficientBorrowableQuantity</c>"] Insufficient borrowable quantity
    /// </summary>
    [Map("InsufficientBorrowableQuantity")]
    InsufficientBorrowableQuantity,
    /// <summary>
    /// ["<c>InsufficientFunds</c>"] Insufficient funds
    /// </summary>
    [Map("InsufficientFunds")]
    InsufficientFunds,
    /// <summary>
    /// ["<c>InsufficientLiquidity</c>"] Insufficient liquidity
    /// </summary>
    [Map("InsufficientLiquidity")]
    InsufficientLiquidity,
    /// <summary>
    /// ["<c>InvalidPrice</c>"] Invalid price
    /// </summary>
    [Map("InvalidPrice")]
    InvalidPrice,
    /// <summary>
    /// ["<c>InvalidQuantity</c>"] Invalid quantity
    /// </summary>
    [Map("InvalidQuantity")]
    InvalidQuantity,
    /// <summary>
    /// ["<c>ImmediateOrCancel</c>"] Immediate or cancel
    /// </summary>
    [Map("ImmediateOrCancel")]
    ImmediateOrCancel,
    /// <summary>
    /// ["<c>InsufficientMargin</c>"] Insufficient margin
    /// </summary>
    [Map("InsufficientMargin")]
    InsufficientMargin,
    /// <summary>
    /// ["<c>Liquidation</c>"] Liquidation
    /// </summary>
    [Map("Liquidation")]
    Liquidation,
    /// <summary>
    /// ["<c>NegativeEquity</c>"] Negative equity
    /// </summary>
    [Map("NegativeEquity")]
    NegativeEquity,
    /// <summary>
    /// ["<c>PostOnlyMode</c>"] Post only mode
    /// </summary>
    [Map("PostOnlyMode")]
    PostOnlyMode,
    /// <summary>
    /// ["<c>PostOnlyTaker</c>"] Post only taker
    /// </summary>
    [Map("PostOnlyTaker")]
    PostOnlyTaker,
    /// <summary>
    /// ["<c>PriceOutOfBounds</c>"] Price out of bounds
    /// </summary>
    [Map("PriceOutOfBounds")]
    PriceOutOfBounds,
    /// <summary>
    /// ["<c>ReduceOnlyNotReduced</c>"] Reduce only not reduced
    /// </summary>
    [Map("ReduceOnlyNotReduced")]
    ReduceOnlyNotReduced,
    /// <summary>
    /// ["<c>SelfTradePrevention</c>"] Self trade prevention
    /// </summary>
    [Map("SelfTradePrevention")]
    SelfTradePrevention,
    /// <summary>
    /// ["<c>StopWithoutPosition</c>"] Stop without position
    /// </summary>
    [Map("StopWithoutPosition")]
    StopWithoutPosition,
    /// <summary>
    /// ["<c>PriceImpact</c>"] Price impact
    /// </summary>
    [Map("PriceImpact")]
    PriceImpact,
    /// <summary>
    /// ["<c>Unknown</c>"] Unknown
    /// </summary>
    [Map("Unknown")]
    Unknown,
    /// <summary>
    /// ["<c>UserPermissions</c>"] User permissions
    /// </summary>
    [Map("UserPermissions")]
    UserPermissions,
    /// <summary>
    /// ["<c>MaxStopOrdersPerPosition</c>"] Max stop orders per position
    /// </summary>
    [Map("MaxStopOrdersPerPosition")]
    MaxStopOrdersPerPosition,
    /// <summary>
    /// ["<c>PositionLimit</c>"] Position limit
    /// </summary>
    [Map("PositionLimit")]
    PositionLimit,
    /// <summary>
    /// ["<c>SlippageToleranceExceeded</c>"] Slippage tolerance exceeded
    /// </summary>
    [Map("SlippageToleranceExceeded")]
    SlippageToleranceExceeded,
    /// <summary>
    /// ["<c>MarketOrderSpreadExceeded</c>"] Market order spread exceeded
    /// </summary>
    [Map("MarketOrderSpreadExceeded")]
    MarketOrderSpreadExceeded,
}
