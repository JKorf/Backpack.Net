using Backpack.Net.Enums;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get Mark Price

        public GetMarkPriceOptions GetMarkPriceOptions { get; } = new GetMarkPriceOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedMarkPrice>> IGetMarkPrice.GetMarkPriceAsync(GetMarkPriceRequest request, CancellationToken ct)
            => await GetMarkPriceAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedMarkPrice>> GetMarkPriceAsync(GetMarkPriceRequest request, CancellationToken ct = default)
        {
            var error = GetMarkPriceOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedMarkPrice>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var result = await _api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedMarkPrice>(result);

            var item = result.Data.FirstOrDefault(x => x.Symbol == symbol);
            if (item == null)
                return HttpResult.Fail<SharedMarkPrice>(result, Missing("No mark price for " + symbol));

            return HttpResult.Ok(result, new SharedMarkPrice(request.Symbol, symbol, item.MarkPrice));
        }

        #endregion

        #region Get All Mark Prices

        public GetAllMarkPricesOptions GetAllMarkPricesOptions { get; } = new GetAllMarkPricesOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedMarkPrice[]>> IGetAllMarkPrices.GetAllMarkPricesAsync(GetAllMarkPricesRequest request, CancellationToken ct)
            => await GetAllMarkPricesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedMarkPrice[]>> GetAllMarkPricesAsync(GetAllMarkPricesRequest request, CancellationToken ct = default)
        {
            var error = GetAllMarkPricesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedMarkPrice[]>(Exchange, error);

            var result = await _api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedMarkPrice[]>(result);

            return HttpResult.Ok(result, result.Data
                .Select(x => new SharedMarkPrice(ParseSymbol(x.Symbol), x.Symbol, x.MarkPrice)).ToArray());
        }

        #endregion

        #region Get Index Price

        public GetIndexPriceOptions GetIndexPriceOptions { get; } = new GetIndexPriceOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedIndexPrice>> IGetIndexPrice.GetIndexPriceAsync(GetIndexPriceRequest request, CancellationToken ct)
            => await GetIndexPriceAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedIndexPrice>> GetIndexPriceAsync(GetIndexPriceRequest request, CancellationToken ct = default)
        {
            var error = GetIndexPriceOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedIndexPrice>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var result = await _api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedIndexPrice>(result);

            var item = result.Data.FirstOrDefault(x => x.Symbol == symbol);
            if (item?.IndexPrice == null)
                return HttpResult.Fail<SharedIndexPrice>(result, Missing("No index price for " + symbol));

            return HttpResult.Ok(result, new SharedIndexPrice(request.Symbol, symbol, item.IndexPrice.Value));
        }

        #endregion

        #region Get All Index Prices

        public GetAllIndexPricesOptions GetAllIndexPricesOptions { get; } = new GetAllIndexPricesOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedIndexPrice[]>> IGetAllIndexPrices.GetAllIndexPricesAsync(GetAllIndexPricesRequest request, CancellationToken ct)
            => await GetAllIndexPricesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedIndexPrice[]>> GetAllIndexPricesAsync(GetAllIndexPricesRequest request, CancellationToken ct = default)
        {
            var error = GetAllIndexPricesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedIndexPrice[]>(Exchange, error);

            var result = await _api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedIndexPrice[]>(result);

            return HttpResult.Ok(result, result.Data.Where(x => x.IndexPrice.HasValue)
                .Select(x => new SharedIndexPrice(ParseSymbol(x.Symbol), x.Symbol, x.IndexPrice!.Value)).ToArray());
        }

        #endregion

        #region Get Funding Info

        public GetFundingInfoOptions GetFundingInfoOptions { get; } = new GetFundingInfoOptions(_exchangeName, false, false, false, 1, false);

        async Task<IExchangeCallResult<SharedFundingInfo>> IGetFundingInfo.GetFundingInfoAsync(GetFundingInfoRequest request, CancellationToken ct)
            => await GetFundingInfoAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingInfo>> GetFundingInfoAsync(GetFundingInfoRequest request, CancellationToken ct = default)
        {
            var error = GetFundingInfoOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedFundingInfo>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var result = await _api.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingInfo>(result);

            var item = result.Data.FirstOrDefault(x => x.Symbol == symbol);
            if (item?.FundingRate == null)
                return HttpResult.Fail<SharedFundingInfo>(result, Missing("No funding rate for " + symbol));

            return HttpResult.Ok(result, new SharedFundingInfo(item.FundingRate.Value, item.NextFundingTime, null));
        }

        #endregion

        #region Get Open Interest

        public GetOpenInterestOptions GetOpenInterestOptions { get; } = new GetOpenInterestOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedOpenInterest>> IGetOpenInterest.GetOpenInterestAsync(GetOpenInterestRequest request, CancellationToken ct)
            => await GetOpenInterestAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedOpenInterest>> GetOpenInterestAsync(GetOpenInterestRequest request, CancellationToken ct = default)
        {
            var error = GetOpenInterestOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedOpenInterest>(Exchange, error);

            var symbol = request.SymbolName(FormatSymbol);
            var result = await _api.ExchangeData.GetOpenInterestAsync([SymbolType.Perpetual], symbol, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedOpenInterest>(result);

            var item = result.Data.FirstOrDefault(x => x.Symbol == symbol);
            if (item?.OpenInterest == null)
                return HttpResult.Fail<SharedOpenInterest>(result, Missing("No open interest for " + symbol));

            return HttpResult.Ok(result, new SharedOpenInterest(new SharedOrderQuantity(contractQuantity: item.OpenInterest)));
        }

        #endregion

        #region Get Funding Rate History

        public GetFundingRateHistoryOptions GetFundingRateHistoryOptions { get; } = new GetFundingRateHistoryOptions(_exchangeName, false, true, false, 10000, false);

        async Task<IExchangeCallResult<SharedFundingRate[]>> IGetFundingRateHistory.GetFundingRateHistoryAsync(GetFundingRateHistoryRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetFundingRateHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingRate[]>> GetFundingRateHistoryAsync(GetFundingRateHistoryRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetFundingRateHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetFundingRateHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedFundingRate[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var direction = DataDirection.Descending;
            var result = await _api.ExchangeData.GetFundingRatesAsync(request.SymbolName(FormatSymbol),
                limit, nextPageToken?.Offset, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingRate[]>(result);

            var data = ExchangeHelpers.ApplyFilter(result.Data, x => x.IntervalEndTime, request.StartTime, request.EndTime, direction)
                .Select(x => new SharedFundingRate(x.FundingRate, x.IntervalEndTime)).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion

        #region Get User Funding History

        public GetUserFundingHistoryOptions GetUserFundingHistoryOptions { get; } = new GetUserFundingHistoryOptions(_exchangeName, true, true, false, 1000, true);

        async Task<IExchangeCallResult<SharedFundingFee[]>> IGetUserFundingHistory.GetUserFundingHistoryAsync(GetUserFundingHistoryRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetUserFundingHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFundingFee[]>> GetUserFundingHistoryAsync(GetUserFundingHistoryRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetUserFundingHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetUserFundingHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedFundingFee[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var direction = request.Direction ?? DataDirection.Descending;
            if (request.Symbol != null && request.Symbol.TradingMode != TradingMode.PerpetualLinear)
                return HttpResult.Fail<SharedFundingFee[]>(Exchange, ArgumentError.Invalid(nameof(request.Symbol), "Expected a linear perpetual symbol"));

            var result = await _api.Account.GetFundingPaymentsAsync(request.Symbol?.GetSymbol(FormatSymbol), Sort(direction),
                limit, nextPageToken?.Offset, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFundingFee[]>(result);

            var data = ExchangeHelpers.ApplyFilter(result.Data, x => x.IntervalEndTimestamp, request.StartTime, request.EndTime, direction)
                .Select(x => new SharedFundingFee(x.Symbol, x.Quantity, x.IntervalEndTimestamp)).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion
    }
}
