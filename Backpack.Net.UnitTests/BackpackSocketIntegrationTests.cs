using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using Backpack.Net.Clients;
using Backpack.Net.Objects.Options;

namespace Backpack.Net.UnitTests
{
    [NonParallelizable]
    internal class BackpackSocketIntegrationTests : SocketIntegrationTest<BackpackSocketClient>
    {
        public override bool Run { get; set; } = false;

        public BackpackSocketIntegrationTests()
        {
        }

        public override BackpackSocketClient GetClient(ILoggerFactory loggerFactory)
        {
            var key = Environment.GetEnvironmentVariable("APIKEY");
            var sec = Environment.GetEnvironmentVariable("APISECRET");

            Authenticated = key != null && sec != null;
            return new BackpackSocketClient(Options.Create(new BackpackSocketOptions
            {
                OutputOriginalData = true,
                ApiCredentials = Authenticated ? new BackpackCredentials(key, sec) : null
            }), loggerFactory);
        }

        [TestCase]
        public async Task TestSubscriptions()
        {
            //await RunAndCheckUpdate<>((client, updateHandler) => client.SpotApi.Account.SubscribeToUserDataUpdatesAsync(default, default, default, default, default, default, default, default), false, true);
            //await RunAndCheckUpdate<>((client, updateHandler) => client.SpotApi.ExchangeData.SubscribeToTickerUpdatesAsync("ETHUSDT", updateHandler, default), true, false);
        } 
    }
}
