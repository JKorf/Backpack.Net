using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get Ticker

        public GetTickerOptions GetTickerOptions { get; } = new GetTickerOptions(_exchangeName);

        async Task<IExchangeCallResult<SharedTicker>> IGetTicker.GetTickerAsync(GetTickerRequest request, CancellationToken ct)
            => await GetTickerAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTicker>> GetTickerAsync(GetTickerRequest request, CancellationToken ct = default)
        {
            var error = GetTickerOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedTicker>(Exchange, error);

            var result = await _api.ExchangeData.GetTickerAsync(request.SymbolName(FormatSymbol), ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, MapTicker(result.Data, request.Symbol)) : HttpResult.Fail<SharedTicker>(result);
        }

        #endregion

        #region Get All Tickers

        public GetAllTickersOptions GetAllTickersOptions { get; } = new GetAllTickersOptions(_exchangeName);

        async Task<IExchangeCallResult<SharedTicker[]>> IGetAllTickers.GetAllTickersAsync(GetTickersRequest request, CancellationToken ct)
            => await GetAllTickersAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTicker[]>> GetAllTickersAsync(GetTickersRequest request, CancellationToken ct = default)
        {
            var error = GetAllTickersOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedTicker[]>(Exchange, error);

            SymbolType[] types = request.TradingMode switch
            {
                TradingMode.Spot => [SymbolType.Spot],
                TradingMode.PerpetualLinear => [SymbolType.Perpetual],
                _ => [SymbolType.Spot, SymbolType.Perpetual]
            };
            var result = await _api.ExchangeData.GetTickersAsync(types, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedTicker[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => MapTicker(x, ParseSymbol(x.Symbol))).ToArray());
        }

        #endregion

        #region Get Order Book

        public GetOrderBookOptions GetOrderBookOptions { get; } = new GetOrderBookOptions(_exchangeName, true, [5, 10, 20, 50, 100, 500, 1000], false);

        async Task<IExchangeCallResult<SharedOrderBook>> IGetOrderBook.GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct)
            => await GetOrderBookAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedOrderBook>> GetOrderBookAsync(GetOrderBookRequest request, CancellationToken ct = default)
        {
            var error = GetOrderBookOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedOrderBook>(Exchange, error);

            var result = await _api.ExchangeData.GetOrderBookAsync(request.SymbolName(FormatSymbol), request.Limit, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedOrderBook>(result);

            return HttpResult.Ok(result, new SharedOrderBook(SharedQuantityType.BaseAsset, result.Data.LastUpdateId, result.Data.Asks, result.Data.Bids));
        }

        #endregion

        #region Get Recent Trades

        public GetRecentTradesOptions GetRecentTradesOptions { get; } = new GetRecentTradesOptions(_exchangeName, 1000, false);

        async Task<IExchangeCallResult<SharedTrade[]>> IGetRecentTrades.GetRecentTradesAsync(GetRecentTradesRequest request, CancellationToken ct)
            => await GetRecentTradesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTrade[]>> GetRecentTradesAsync(GetRecentTradesRequest request, CancellationToken ct = default)
        {
            var error = GetRecentTradesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedTrade[]>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var result = await _api.ExchangeData.GetRecentTradesAsync(symbol, request.Limit, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedTrade[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => MapTrade(x, request.Symbol!, symbol)).ToArray());
        }

        #endregion

        #region Get Trade History

        public GetTradeHistoryOptions GetTradeHistoryOptions { get; } = new GetTradeHistoryOptions(_exchangeName, false, true, false, 1000, false)
        {
            RequestNotes = "The exchange exposes the latest 10000 trades. Time filtering is applied to each page."
        };

        async Task<IExchangeCallResult<SharedTrade[]>> IGetTradeHistory.GetTradeHistoryAsync(GetTradeHistoryRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetTradeHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedTrade[]>> GetTradeHistoryAsync(GetTradeHistoryRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetTradeHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetTradeHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedTrade[]>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var offset = nextPageToken?.Offset ?? 0;
            var limit = Math.Min(request.Limit ?? 100, 10000 - offset);
            if (limit <= 0)
                return HttpResult.Fail<SharedTrade[]>(Exchange, ArgumentError.Invalid(nameof(offset), "Historical trades are limited to the latest 10000 records"));

            var result = await _api.ExchangeData.GetHistoricalTradesAsync(symbol, limit, offset, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedTrade[]>(result);

            var data = ExchangeHelpers.ApplyFilter(result.Data, x => x.Timestamp, request.StartTime, request.EndTime, DataDirection.Descending);
            var next = offset + limit >= 10000 || result.Data.Any(x => x.Timestamp < request.StartTime)
                ? null : NextOffset(nextPageToken, result.Data.Length, limit);
            return HttpResult.Ok(result, data.Select(x => MapTrade(x, request.Symbol!, symbol)).ToArray(), next);
        }

        #endregion

        private static SharedTicker MapTicker(BackpackTicker ticker, SharedSymbol? symbol)
            => new SharedTicker(symbol, ticker.Symbol, ticker.LastPrice, ticker.HighPrice, ticker.LowPrice,
                new SharedOrderQuantity(ticker.Volume, ticker.QuoteVolume), ticker.PriceChangePercent * 100);

        private static SharedTrade MapTrade(BackpackTrade trade, SharedSymbol symbol, string name)
            => new SharedTrade(symbol, name, new SharedOrderQuantity(trade.Quantity, trade.QuoteQuantity), trade.Price, trade.Timestamp)
            {
                Side = trade.IsBuyerMaker ? SharedOrderSide.Sell : SharedOrderSide.Buy
            };
    }
}
