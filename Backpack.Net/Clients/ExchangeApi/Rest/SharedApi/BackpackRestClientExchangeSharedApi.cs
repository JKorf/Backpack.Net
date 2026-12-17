using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using Backpack.Net.Enums;
using System;
using Backpack.Net.Interfaces.Clients.ExchangeApi;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi :
        SharedApiBase,
        IBackpackRestClientExchangeSharedApi
    {
        private readonly BackpackRestClientExchangeApi _api;

        private const string _topicSpotId = BackpackSharedMapping._spotTopic;
        private const string _topicFuturesId = BackpackSharedMapping._futuresTopic;
        private const string _exchangeName = "Backpack";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(BackpackExchange.Metadata, this);

        public BackpackRestClientExchangeSharedApi(BackpackRestClientExchangeApi api)
            : base(
                  SharedTransport.Rest,
                  api,
                  new[] { TradingMode.Spot, TradingMode.PerpetualLinear },
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
                GetSpotSymbolsOptions,
                GetFuturesSymbolsOptions,
                GetTickerOptions,
                GetAllTickersOptions,
                GetOrderBookOptions,
                GetRecentTradesOptions,
                GetTradeHistoryOptions,
                GetMarkPriceOptions,
                GetAllMarkPricesOptions,
                GetIndexPriceOptions,
                GetAllIndexPricesOptions,
                GetFundingInfoOptions,
                GetOpenInterestOptions,
                GetFundingRateHistoryOptions,
                GetUserFundingHistoryOptions,
                GetKlinesOptions,
                GetMarkPriceKlinesOptions,
                GetIndexPriceKlinesOptions,
                GetAllAssetsOptions,
                GetBalancesOptions,
                GetFeeOptions,
                GetDepositAddressesOptions,
                WithdrawOptions,
                GetDepositHistoryOptions,
                GetWithdrawalHistoryOptions,
                GetPositionsOptions,
                GetLeverageOptions,
                SetLeverageOptions,
                GetSpotOrderOptions,
                CancelSpotOrderOptions,
                GetSpotOrderByClientOrderIdOptions,
                CancelSpotOrderByClientOrderIdOptions,
                CancelAllSpotSymbolOrdersOptions,
                GetOpenSpotOrdersOptions,
                GetClosedSpotOrdersOptions,
                GetSpotOrderTradesOptions,
                GetSpotUserTradeHistoryOptions,
                PlaceSpotOrderOptions,
                PlaceMultipleSpotOrdersOptions,
                GetFuturesOrderOptions,
                CancelFuturesOrderOptions,
                GetFuturesOrderByClientOrderIdOptions,
                CancelFuturesOrderByClientOrderIdOptions,
                CancelAllFuturesSymbolOrdersOptions,
                GetOpenFuturesOrdersOptions,
                GetClosedFuturesOrdersOptions,
                GetFuturesOrderTradesOptions,
                GetFuturesUserTradeHistoryOptions,
                PlaceFuturesOrderOptions,
                PlaceMultipleFuturesOrdersOptions);
        }

        private SharedSymbol? ParseSymbol(string name) => BackpackSharedMapping.ParseSymbol(name, _api.EnvironmentName);

        private static ServerError Missing(string message) => new ServerError(ErrorInfo.Unknown with { Message = message });

        private static SortDirection Sort(DataDirection direction)
            => direction == DataDirection.Ascending ? SortDirection.Ascending : SortDirection.Descending;

        private static ArgumentError? ValidatePage(int? limit, int maximum, PageRequest? page)
        {
            if (limit <= 0 || limit > maximum)
                return ArgumentError.Invalid(nameof(limit), $"Limit must be between 1 and {maximum}");
            if (page?.Offset < 0 || page?.Offset > int.MaxValue - maximum)
                return ArgumentError.Invalid(nameof(page.Offset), "Invalid page offset");
            return null;
        }

        private static PageRequest? NextOffset(PageRequest? page, int count, int limit)
            => count == 0 || count < limit ? null : new PageRequest { Offset = (page?.Offset ?? 0) + count };
    }
}
