using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Order placement, cancellation and trading history
    /// </summary>
    /// <remarks>Authenticated requests require .NET 8 or later.</remarks>
    public interface IBackpackRestClientExchangeApiTrading
    {
        /// <summary>
        /// Get a single order resting on the order book
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/get_order" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/order<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="orderId">["<c>orderId</c>"] Exchange order ID. Specify either this or clientId</param>
        /// <param name="clientId">["<c>clientId</c>"] Client order ID. Specify either this or orderId</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder>> GetOpenOrderAsync(string symbol, string? orderId = null, long? clientId = null, CancellationToken ct = default);

        /// <summary>
        /// Place a limit or market order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/execute_order" /><br />
        /// Endpoint:<br />
        /// POST /api/v1/order<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="orderType">["<c>orderType</c>"] Limit or market order</param>
        /// <param name="quantity">["<c>quantity</c>"] Base asset quantity. Required for limit orders. For market orders, specify this or quoteQuantity</param>
        /// <param name="price">["<c>price</c>"] Limit price</param>
        /// <param name="quoteQuantity">["<c>quoteQuantity</c>"] Quantity in the quote asset for a market order</param>
        /// <param name="clientId">["<c>clientId</c>"] Client order ID</param>
        /// <param name="timeInForce">["<c>timeInForce</c>"] Order lifetime</param>
        /// <param name="postOnly">["<c>postOnly</c>"] Only add liquidity to the order book</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Only reduce the existing futures position</param>
        /// <param name="selfTradePrevention">["<c>selfTradePrevention</c>"] Action when matching against your own order</param>
        /// <param name="autoBorrow">["<c>autoBorrow</c>"] Automatically borrow assets for a spot margin order</param>
        /// <param name="autoBorrowRepay">["<c>autoBorrowRepay</c>"] Automatically repay borrowed assets</param>
        /// <param name="autoLend">["<c>autoLend</c>"] Automatically lend available assets</param>
        /// <param name="autoLendRedeem">["<c>autoLendRedeem</c>"] Automatically redeem lent assets</param>
        /// <param name="triggerBy">["<c>triggerBy</c>"] Reference price for a conditional order</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Conditional order trigger price</param>
        /// <param name="triggerQuantity">["<c>triggerQuantity</c>"] Conditional order trigger quantity</param>
        /// <param name="stopLossTriggerBy">["<c>stopLossTriggerBy</c>"] Reference price for the stop loss</param>
        /// <param name="stopLossTriggerPrice">["<c>stopLossTriggerPrice</c>"] Stop loss trigger price</param>
        /// <param name="stopLossLimitPrice">["<c>stopLossLimitPrice</c>"] Limit price after the stop loss triggers</param>
        /// <param name="takeProfitTriggerBy">["<c>takeProfitTriggerBy</c>"] Reference price for the take profit</param>
        /// <param name="takeProfitTriggerPrice">["<c>takeProfitTriggerPrice</c>"] Take profit trigger price</param>
        /// <param name="takeProfitLimitPrice">["<c>takeProfitLimitPrice</c>"] Limit price after the take profit triggers</param>
        /// <param name="slippageTolerance">["<c>slippageTolerance</c>"] Maximum allowed slippage</param>
        /// <param name="slippageToleranceType">["<c>slippageToleranceType</c>"] Unit of slippage tolerance</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder>> PlaceOrderAsync(
            string symbol,
            OrderSide side,
            OrderType orderType,
            decimal? quantity = null,
            decimal? price = null,
            decimal? quoteQuantity = null,
            long? clientId = null,
            TimeInForce? timeInForce = null,
            bool? postOnly = null,
            bool? reduceOnly = null,
            SelfTradePrevention? selfTradePrevention = null,
            bool? autoBorrow = null,
            bool? autoBorrowRepay = null,
            bool? autoLend = null,
            bool? autoLendRedeem = null,
            TriggerPriceType? triggerBy = null,
            decimal? triggerPrice = null,
            decimal? triggerQuantity = null,
            TriggerPriceType? stopLossTriggerBy = null,
            decimal? stopLossTriggerPrice = null,
            decimal? stopLossLimitPrice = null,
            TriggerPriceType? takeProfitTriggerBy = null,
            decimal? takeProfitTriggerPrice = null,
            decimal? takeProfitLimitPrice = null,
            decimal? slippageTolerance = null,
            SlippageToleranceType? slippageToleranceType = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel one open order. HTTP 202 indicates acceptance with no order data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/cancel_order" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v1/order<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="orderId">["<c>orderId</c>"] Exchange order ID. Specify either this or clientId</param>
        /// <param name="clientId">["<c>clientId</c>"] Client order ID. Specify either this or orderId</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder?>> CancelOrderAsync(string symbol, string? orderId = null, long? clientId = null, CancellationToken ct = default);

        /// <summary>
        /// Place 1 to 50 orders. Check each result for success in the original submission order
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/execute_order_batch" /><br />
        /// Endpoint:<br />
        /// POST /api/v1/orders<br />
        /// </para>
        /// </summary>
        /// <param name="orders">["<c>orders</c>"] Orders to submit as a JSON array</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<CallResult<BackpackOrder>[]>> PlaceMultipleOrdersAsync(IEnumerable<BackpackOrderRequest> orders, CancellationToken ct = default);

        /// <summary>
        /// Get open orders matching the specified filters
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/get_open_orders" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/orders<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Filter by symbol type</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder[]>> GetOpenOrdersAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel matching open orders. HTTP 202 indicates acceptance with no order data
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/cancel_open_orders" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v1/orders<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol. Omit to cancel across all open symbols</param>
        /// <param name="orderType">["<c>orderType</c>"] Restrict cancellation to a category of orders</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder[]?>> CancelAllOrdersAsync(string? symbol = null, CancelOrderType? orderType = null, CancellationToken ct = default);

        /// <summary>
        /// Get trades executed for the account
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/get_fills" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/fills<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Filter by symbol type</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order ID</param>
        /// <param name="strategyId">["<c>strategyId</c>"] Filter by strategy ID</param>
        /// <param name="tradeType">["<c>fillType</c>"] Filter by trade type</param>
        /// <param name="assetClass">["<c>assetClass</c>"] Filter by asset class</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="startTime">["<c>from</c>"] Inclusive UTC start time</param>
        /// <param name="endTime">["<c>to</c>"] Exclusive UTC end time</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackUserTrade[]>> GetUserTradesAsync(
            SymbolType? type = null,
            string? symbol = null,
            string? orderId = null,
            string? strategyId = null,
            TradeType? tradeType = null,
            AssetClass? assetClass = null,
            SortDirection? sortDirection = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get historical orders, including completed orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Order/operation/get_order_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/orders<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Filter by symbol type</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order ID</param>
        /// <param name="strategyId">["<c>strategyId</c>"] Filter by strategy ID</param>
        /// <param name="assetClass">["<c>assetClass</c>"] Filter by asset class</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrder[]>> GetOrderHistoryAsync(
            SymbolType? type = null,
            string? symbol = null,
            string? orderId = null,
            string? strategyId = null,
            AssetClass? assetClass = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Position/operation/get_positions" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/position<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Filter by symbol type</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackPosition[]>> GetOpenPositionsAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical positions, including open and closed positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Position/operation/get_position_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/position<br />
        /// </para>
        /// </summary>
        /// <param name="types">["<c>marketType</c>"] Filter by symbol types</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="state">["<c>state</c>"] Filter by position state</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackPositionHistory[]>> GetPositionHistoryAsync(
            IEnumerable<SymbolType>? types = null,
            string? symbol = null,
            PositionState? state = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);
    }
}
