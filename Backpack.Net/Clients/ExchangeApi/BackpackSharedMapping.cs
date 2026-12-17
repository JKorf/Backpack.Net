using Backpack.Net.Enums;
using CryptoExchange.Net;
using CryptoExchange.Net.SharedApis;
using System;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal static class BackpackSharedMapping
    {
        internal const string _spotTopic = "BackpackSpot";
        internal const string _futuresTopic = "BackpackFutures";

        internal static SharedSymbol? ParseSymbol(string name, string environment)
        {
            var perpetual = name.EndsWith("_PERP", StringComparison.Ordinal);
            var cached = ExchangeSymbolCache.ParseSymbol(perpetual ? _futuresTopic : _spotTopic, environment, null, name);
            if (cached != null)
                return cached;

            // Account streams include markets outside the supported spot and linear perpetual modes.
            if (!perpetual && (name.EndsWith("_RFQ", StringComparison.Ordinal) || name.EndsWith("_IPERP", StringComparison.Ordinal)))
                return null;

            var pair = perpetual ? name.Substring(0, name.Length - 5) : name;
            var separator = pair.LastIndexOf('_');
            return separator < 1 ? null : new SharedSymbol(perpetual ? TradingMode.PerpetualLinear : TradingMode.Spot,
                pair.Substring(0, separator), pair.Substring(separator + 1), name);
        }

        internal static SharedOrderStatus MapStatus(OrderStatus status) => status switch
        {
            OrderStatus.Filled => SharedOrderStatus.Filled,
            OrderStatus.Canceled or OrderStatus.Expired or OrderStatus.TriggerFailed => SharedOrderStatus.Canceled,
            OrderStatus.New or OrderStatus.PartiallyFilled or OrderStatus.TriggerPending => SharedOrderStatus.Open,
            _ => SharedOrderStatus.Unknown
        };
    }
}
