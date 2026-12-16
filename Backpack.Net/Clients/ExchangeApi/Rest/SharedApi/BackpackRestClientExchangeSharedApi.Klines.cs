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
        #region Get Klines

        public GetKlinesOptions GetKlinesOptions { get; } = new GetKlinesOptions(_exchangeName, true, true, true, 1000, false);

        async Task<IExchangeCallResult<SharedKline[]>> IGetKlines.GetKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetKlinesAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedKline[]>> GetKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetKlinesOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetKlinesOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedKline[]>(Exchange, error);

            return await GetCandlesAsync(request, nextPageToken, KlinePriceType.Last,
                (symbol, x) => new SharedKline(request.Symbol, symbol, x.OpenTime, x.ClosePrice!.Value, x.HighPrice!.Value,
                    x.LowPrice!.Value, x.OpenPrice!.Value, new SharedOrderQuantity(x.Volume, x.QuoteVolume)), ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Mark Price Klines

        public GetMarkPriceKlinesOptions GetMarkPriceKlinesOptions { get; } = new GetMarkPriceKlinesOptions(_exchangeName, true, true, true, 1000, false);

        async Task<IExchangeCallResult<SharedFuturesKline[]>> IGetMarkPriceKlines.GetMarkPriceKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetMarkPriceKlinesAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesKline[]>> GetMarkPriceKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetMarkPriceKlinesOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetMarkPriceKlinesOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedFuturesKline[]>(Exchange, error);

            return await GetCandlesAsync(request, nextPageToken, KlinePriceType.Mark,
                (symbol, x) => new SharedFuturesKline(request.Symbol, symbol, x.OpenTime, x.ClosePrice!.Value, x.HighPrice!.Value,
                    x.LowPrice!.Value, x.OpenPrice!.Value), ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Index Price Klines

        public GetIndexPriceKlinesOptions GetIndexPriceKlinesOptions { get; } = new GetIndexPriceKlinesOptions(_exchangeName, true, true, true, 1000, false);

        async Task<IExchangeCallResult<SharedFuturesKline[]>> IGetIndexPriceKlines.GetIndexPriceKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetIndexPriceKlinesAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesKline[]>> GetIndexPriceKlinesAsync(GetKlinesRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetIndexPriceKlinesOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetIndexPriceKlinesOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedFuturesKline[]>(Exchange, error);

            return await GetCandlesAsync(request, nextPageToken, KlinePriceType.Index,
                (symbol, x) => new SharedFuturesKline(request.Symbol, symbol, x.OpenTime, x.ClosePrice!.Value, x.HighPrice!.Value,
                    x.LowPrice!.Value, x.OpenPrice!.Value), ct).ConfigureAwait(false);
        }

        #endregion

        private async Task<HttpResult<T[]>> GetCandlesAsync<T>(GetKlinesRequest request, PageRequest? page,
            KlinePriceType priceType, Func<string, BackpackKline, T> convert, CancellationToken ct)
        {
            var symbol = request.SymbolName(FormatSymbol);
            var interval = (KlineInterval)Enum.Parse(typeof(KlineInterval), request.Interval.ToString());
            var direction = request.Direction ?? (request.StartTime.HasValue ? DataDirection.Ascending : DataDirection.Descending);
            var limit = request.Limit ?? 1000;
            var end = page?.EndTime ?? request.EndTime ?? DateTime.UtcNow;
            var start = page?.StartTime ?? request.StartTime;
            DateTime Shift(DateTime time, int count) => interval == KlineInterval.OneMonth
                ? time.AddMonths(count)
                : time.AddSeconds((long)count * (int)request.Interval);

            // Backpack accepts a time window instead of a candle count.
            if (start > end)
                return HttpResult.Fail<T[]>(Exchange, ArgumentError.Invalid(nameof(request.StartTime), "Start time must not exceed end time"));

            var from = end < Shift(DateTime.MinValue, limit) ? DateTime.MinValue : Shift(end, -limit);
            if (start.HasValue && (direction == DataDirection.Ascending || start.Value > from))
                from = start.Value;
            var to = end;
            if (direction == DataDirection.Ascending && from < Shift(DateTime.MaxValue, -limit))
            {
                var windowEnd = Shift(from, limit);
                if (windowEnd < end)
                    to = windowEnd;
            }
            var result = await _api.ExchangeData.GetKlinesAsync(symbol, interval, from, priceType, endTime: to, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<T[]>(result);

            var candles = ExchangeHelpers.ApplyFilter(result.Data, x => x.OpenTime, start, end, direction)
                .Where(x => x.OpenPrice.HasValue && x.HighPrice.HasValue && x.LowPrice.HasValue && x.ClosePrice.HasValue)
                .Take(limit).ToArray();
            PageRequest? next = null;
            if (candles.Length > 0)
            {
                var last = candles[candles.Length - 1].OpenTime;
                if (direction == DataDirection.Ascending && last < Shift(DateTime.MaxValue, -1) && Shift(last, 1) < end)
                    next = new PageRequest { StartTime = Shift(last, 1), EndTime = end };
                else if (direction == DataDirection.Descending && (!start.HasValue || last > start) && last < end && last > DateTime.MinValue)
                    next = new PageRequest { EndTime = last.AddSeconds(-1) };
            }

            return HttpResult.Ok(result, candles.Select(x => convert(symbol, x)).ToArray(), next);
        }
    }
}
