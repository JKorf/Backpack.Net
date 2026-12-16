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
        /// 
        /// <para><a href="XXX" /></para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get list of support symbols/markets
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Markets/operation/get_markets" /><br />
        /// Endpoint:<br />
        /// GET  /api/v1/markets<br />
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
    }
}
