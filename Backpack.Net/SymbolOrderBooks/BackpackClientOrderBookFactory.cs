using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;
using Backpack.Net.Interfaces.Clients;

namespace Backpack.Net.SymbolOrderBooks
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public class BackpackClientOrderBookFactory : ClientOrderBookFactory, IClientOrderBookFactory
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BackpackClientOrderBookFactory(ILoggerFactory logger, IBackpackSharedApiClient api) : base(logger, api)
        {
        }

        /// <inheritdoc />
        public override IClientOrderBook Create(
            SharedSymbol symbol,
            int? levels = null,
            ExchangeParameters? exchangeParameters = null)
        {
            var config = new BookConfig(levels, null)
            {
#warning TODO
                SkipSequenceCheckFirstUpdateAfterSnapshotSet = true,
                MinFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(100),
                MaxFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(250),
            };
            return Create(symbol, config, exchangeParameters);
        }
    }
}
