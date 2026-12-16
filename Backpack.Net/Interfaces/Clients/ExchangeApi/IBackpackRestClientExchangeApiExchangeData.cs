using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Backpack Exchange exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBackpackRestClientExchangeApiExchangeData
    {
        /// <summary>
        /// Get supported assets and their transfer networks
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Assets/operation/get_assets" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/assets<br />
        /// </para>
        /// </summary>
        /// <param name="country">["<c>country</c>"] Two-letter ISO country code</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackAsset[]>> GetAssetsAsync(string? country = null, CancellationToken ct = default);

        /// <summary>
        /// Get collateral and margin parameters by asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Assets/operation/get_collateral_parameters" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/collateral<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackCollateral[]>> GetCollateralAsync(CancellationToken ct = default);

        /// <summary>
        /// Get current borrow and lend pool statistics
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend-Markets/operation/get_borrow_lend_markets" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/borrowLend/markets<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendSymbol[]>> GetBorrowLendSymbolsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get historical borrow and lend statistics
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend-Markets/operation/get_borrow_lend_markets_history" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/borrowLend/markets/history<br />
        /// </para>
        /// </summary>
        /// <param name="interval">["<c>interval</c>"] History interval</param>
        /// <param name="asset">["<c>symbol</c>"] Filter by asset</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendHistory[]>> GetBorrowLendHistoryAsync(BorrowLendInterval interval, string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Get annual percentage yields for borrowing, lending and staking
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend-Markets/operation/get_apy_rates" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/borrowLend/apy<br />
        /// </para>
        /// </summary>
        /// <param name="tierId">["<c>tierId</c>"] VIP tier ID for USDC staking yield</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackApyRates>> GetApyRatesAsync(int? tierId = null, CancellationToken ct = default);

        /// <summary>
        /// Get weekly stock trading sessions in local time
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Stocks/operation/get_market_sessions" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/stockSessions<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackStockSession[]>> GetStockSessionsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get full and partial stock trading holidays
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Stocks/operation/get_market_holidays" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/stockHolidays<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackStockHoliday[]>> GetStockHolidaysAsync(CancellationToken ct = default);

        /// <summary>
        /// Get listed securities and their trading sessions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Stocks/operation/get_securities" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/securities<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackSecurity[]>> GetSecuritiesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get an indicative stock quote or the reason a quote is unavailable
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Stocks/operation/get_stock_indicative_quote" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/stockIndicativeQuote<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Stock ticker, for example AAPL</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="quantity">["<c>quantity</c>"] Number of shares</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackStockIndicativeQuote>> GetStockIndicativeQuoteAsync(string symbol, OrderSide side, decimal quantity, CancellationToken ct = default);

        /// <summary>
        /// Get scheduled corporate actions for listed stocks
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Stocks/operation/get_stock_corporate_action_schedule" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/stocks/corporateActions<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by stock ticker or canonical stock symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackStockCorporateAction[]>> GetStockCorporateActionsAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get the current exchange status
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/System/operation/get_status" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/status<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackSystemStatus>> GetSystemStatusAsync(CancellationToken ct = default);

        /// <summary>
        /// Check whether the exchange is reachable
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/System/operation/ping" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/ping<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> PingAsync(CancellationToken ct = default);

        /// <summary>
        /// Get the current exchange time in UTC
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/System/operation/get_time" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/time<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get public exchange wallet addresses
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/System/operation/get_wallets" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/wallets<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackWallet[]>> GetWalletsAsync(CancellationToken ct = default);

        /// <summary>
        /// Get the most recent public trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Trades/operation/get_recent_trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/trades<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="limit">["<c>limit</c>"] Number of trades. Defaults to 100, maximum 1000</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical public trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Trades/operation/get_historical_trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/trades/history<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="limit">["<c>limit</c>"] Number of trades. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of trades to skip. Defaults to 0. Limit plus offset cannot exceed 10000</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackTrade[]>> GetHistoricalTradesAsync(string symbol, int? limit = null, int? offset = null, CancellationToken ct = default);

        /// <summary>
        /// Get supported symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_markets" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/markets<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Filter by symbol type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackSymbol[]>> GetSymbolsAsync(SymbolType? type = null, CancellationToken ct = default);

        /// <summary>
        /// Get details for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_market" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/market<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackSymbol>> GetSymbolAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get an order book snapshot
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_depth" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/depth<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="limit">["<c>limit</c>"] Levels per side (5, 10, 20, 50, 100, 500 or 1000). Omit for up to 5000</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get K-lines for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_klines" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/klines<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="interval">["<c>interval</c>"] K-line interval</param>
        /// <param name="startTime">["<c>startTime</c>"] UTC start time</param>
        /// <param name="priceType">["<c>priceType</c>"] Price used for the K-lines. Defaults to the last trade price</param>
        /// <param name="source">["<c>source</c>"] Data source. External is only available for tokenized stocks with the last trade price</param>
        /// <param name="fill">["<c>fill</c>"] Fill empty intervals with the previous close. Only External supports false</param>
        /// <param name="endTime">["<c>endTime</c>"] UTC end time. Defaults to now</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime startTime, KlinePriceType? priceType = null, MarketDataSource? source = null, bool? fill = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Get price and volume statistics for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/ticker<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="interval">["<c>interval</c>"] Statistics interval</param>
        /// <param name="source">["<c>source</c>"] Data source. External is only available for tokenized stocks with the one-day interval</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackTicker>> GetTickerAsync(string symbol, TickerInterval? interval = null, MarketDataSource? source = null, CancellationToken ct = default);

        /// <summary>
        /// Get price and volume statistics for all matching symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_tickers" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/tickers<br />
        /// </para>
        /// </summary>
        /// <param name="types">["<c>marketType</c>"] Symbol types. Defaults to spot and perpetual</param>
        /// <param name="interval">["<c>interval</c>"] Statistics interval</param>
        /// <param name="source">["<c>source</c>"] Data source. External is only available for tokenized stocks with the one-day interval</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackTicker[]>> GetTickersAsync(IEnumerable<SymbolType>? types = null, TickerInterval? interval = null, MarketDataSource? source = null, CancellationToken ct = default);

        /// <summary>
        /// Get mark prices, index prices and current funding rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Futures/operation/get_mark_prices" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/markPrices<br />
        /// </para>
        /// </summary>
        /// <param name="type">["<c>marketType</c>"] Symbol type. Defaults to perpetual</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackMarkPrice[]>> GetMarkPricesAsync(SymbolType? type = null, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get current open interest
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Futures/operation/get_open_interest" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/openInterest<br />
        /// </para>
        /// </summary>
        /// <param name="types">["<c>marketType</c>"] Symbol types when no symbol is specified. Defaults to spot and perpetual</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackOpenInterest[]>> GetOpenInterestAsync(IEnumerable<SymbolType>? types = null, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get historical funding rates for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Futures/operation/get_funding_interval_rates" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/fundingRates<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="limit">["<c>limit</c>"] Number of intervals to return. Defaults to 100, maximum 10000</param>
        /// <param name="offset">["<c>offset</c>"] Number of intervals to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackFundingRate[]>> GetFundingRatesAsync(string symbol, int? limit = null, long? offset = null, CancellationToken ct = default);
    }
}
