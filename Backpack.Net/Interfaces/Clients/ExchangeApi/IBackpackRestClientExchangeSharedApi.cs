using CryptoExchange.Net.SharedApis;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Shared interface for Exchange rest API usage
    /// </summary>
    public interface IBackpackRestClientExchangeSharedApi :
        IGetSpotSymbolsRest,
        IGetFuturesSymbolsRest,
        IGetTickerRest,
        IGetAllTickersRest,
        IGetOrderBookRest,
        IGetRecentTradesRest,
        IGetTradeHistoryRest,
        IGetMarkPriceRest,
        IGetAllMarkPricesRest,
        IGetIndexPriceRest,
        IGetAllIndexPricesRest,
        IGetFundingInfoRest,
        IGetOpenInterestRest,
        IGetFundingRateHistoryRest,
        IGetUserFundingHistoryRest,
        IGetKlinesRest,
        IGetMarkPriceKlinesRest,
        IGetIndexPriceKlinesRest,
        IGetAllAssetsRest,
        IGetBalancesRest,
        IGetFeesRest,
        IGetDepositAddressesRest,
        IWithdrawRest,
        IGetDepositHistoryRest,
        IGetWithdrawalHistoryRest,
        IGetPositionsRest,
        IGetLeverageRest,
        ISetLeverageRest,
        IGetSpotOrderRest,
        ICancelSpotOrderRest,
        IGetSpotOrderByClientOrderIdRest,
        ICancelSpotOrderByClientOrderIdRest,
        ICancelAllSpotSymbolOrdersRest,
        IGetOpenSpotOrdersRest,
        IGetClosedSpotOrdersRest,
        IGetSpotOrderTradesRest,
        IGetSpotUserTradeHistoryRest,
        IPlaceSpotOrderRest,
        IPlaceMultipleSpotOrdersRest,
        IGetFuturesOrderRest,
        ICancelFuturesOrderRest,
        IGetFuturesOrderByClientOrderIdRest,
        ICancelFuturesOrderByClientOrderIdRest,
        ICancelAllFuturesSymbolOrdersRest,
        IGetOpenFuturesOrdersRest,
        IGetClosedFuturesOrdersRest,
        IGetFuturesOrderTradesRest,
        IGetFuturesUserTradeHistoryRest,
        IPlaceFuturesOrderRest,
        IPlaceMultipleFuturesOrdersRest
    {
    }
}
