using CryptoExchange.Net.SharedApis;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Shared interface for Exchange socket API usage
    /// </summary>
    /// <remarks>Shared book tickers use zero for an absent price. The native stream exposes null for an empty side.</remarks>
    public interface IBackpackSocketClientExchangeSharedApi :
        ISubscribeBookTickerSocket,
        ISubscribeIncrementalOrderBookSocket,
        ISubscribeKlinesSocket,
        ISubscribeTickerSocket,
        ISubscribeTradesSocket,
        ISubscribeMarkPriceSocket,
        ISubscribeIndexPriceSocket,
        ISubscribeFundingInfoSocket,
        ISubscribeBalancesSocket,
        ISubscribePositionsSocket,
        ISubscribeSpotOrdersSocket,
        ISubscribeFuturesOrdersSocket
    {
    }
}
