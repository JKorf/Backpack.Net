using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using NUnit.Framework;
using System;
using System.Net.Http;
using Backpack.Net.Clients;
using Backpack.Net.Objects.Models;
using Backpack.Net.Objects.Options;

namespace Backpack.Net.UnitTests
{
    [TestFixture()]
    public class BackpackRestClientTests
    {
        // Expected Ed25519 signatures generated independently with Node.js crypto.
        [TestCase("GET", "/api/v1/account", "", "oj8aTxVDhh6gRRgHyuoi39B5M0RQf28G+PoOU26nXTfVP4ivWhHPlfnirV/EE5cVRyP8UH9kHGQ8aEKofYmkDw==")]
        [TestCase("PATCH", "/api/v1/account", "leverageLimit=3.5&autoRepayBorrows=true&autoLend=false&autoBorrowSettlements=true", "LREn11RGnktZvMjVekJdGANZaPGLR31peJRzygItrFR9yWi4GrEGXWOsJNP3npu0YSS/nT8mzv0WqyFMwKZoDg==")]
        [TestCase("GET", "/api/v1/account/limits/borrow", "symbol=SOL", "qPMkrmsz4VoNEGK8Dv1aPB5Ne8PdZAjsuH2Kf1IwUvQQc5xMyRZvMyee2AmMWXyL9+SzHWUySgnAEe+prLiPCw==")]
        [TestCase("GET", "/api/v1/account/limits/order", "symbol=SOL_USDC&side=Bid&price=123.45&reduceOnly=false&autoBorrow=true&autoBorrowRepay=false&autoLendRedeem=true", "/3usVMNyep6vBUysruPfAmqUb0UziW4s0/4Sb7Clpl0TCKRXcc1d9ocmy0zkGpdsqF+YHC8Kcs90RivEtN2CDQ==")]
        [TestCase("GET", "/api/v1/account/limits/withdrawal", "symbol=SOL&autoBorrow=false&autoLendRedeem=true", "JmpxJXY6spZZK40qnbx3vPukdhVFB3sC6uH2jH893IHFUiDMDetf5jxUiQPPVnyq9PjSo33QIxgviDTvqr/OAw==")]
        [TestCase("GET", "/api/v1/borrowLend/positions", "", "CoYvzY3Gzb4OM0t9qIqdTRHp0VXjNBvH2c9K8tB7P95SAoinTazApLnNyIyR1Ys+3Z5V8EHKvZYI9SCn/9mRAw==")]
        [TestCase("POST", "/api/v1/borrowLend", "symbol=SOL&side=Lend&quantity=12.5", "F4fvPdiuV/k4vNW3qYgujaYM4QkCX8dkZWohYQMtvIrMyVCyHa87lfzxLdiWar6aqH14HcHjt8kibNWwSa97AQ==")]
        [TestCase("GET", "/wapi/v1/history/borrowLend", "sources=Manual,SpotMargin", "e03or76+5a4UQF83QEWABk56WY2qW7KDRHB/muMhGJ5wi5B+n/plX1xrhP5icskR2jVDV9tS1sJ49zMdI3+tAQ==")]
        [TestCase("GET", "/wapi/v1/history/interest", "asset=SOL", "lGOTZW6/zn5yjRpOkIoTsu0hbQxjdKqnxD4mgfuGfLfbAnogZnh18YoAuaZglPXewDN0NGsTuOeSDdBCNvCMBg==")]
        [TestCase("GET", "/wapi/v1/history/borrowLend/positions", "state=Closed", "jNaIpaaAoOWiZl6Xvt5oRJf20jOppr5iZZvM02UJKEwKIa3HfW74t64KXTUGedQtXtfxCmsDtVQye6nbYplZDA==")]
        public void CheckAccountSignature(string method, string path, string fields, string expected)
        {
            using var client = new BackpackRestClient();
            var authProvider = new BackpackAuthenticationProvider(new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed));
            var parameters = new Parameters(new ParameterSerializationSettings { Sort = false });
            foreach (var field in fields.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var pair = field.Split('=');
                if (method == "PATCH" && bool.TryParse(pair[1], out var flag))
                    parameters.Add(pair[0], flag);
                else
                    parameters.Add(pair[0], pair[1]);
            }

            CryptoExchange.Net.Testing.TestHelpers.CheckSignature(
                (RestApiClient)client.ExchangeApi, authProvider, new HttpMethod(method), path,
                (_, _, headers) => headers!["X-Signature"], expected, parameters,
                new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        }

        [Test]
        public void CheckPositionHistorySignature()
        {
            using var client = new BackpackRestClient();
            var authProvider = new BackpackAuthenticationProvider(new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed));
            var parameters = new Parameters(new ParameterSerializationSettings { Sort = false });
            parameters.Add("state", "Closed");
            parameters.AddArray("marketType", new[] { "PERP", "DATED" });

            CryptoExchange.Net.Testing.TestHelpers.CheckSignature(
                (RestApiClient)client.ExchangeApi, authProvider, HttpMethod.Get, "/wapi/v1/history/position",
                (_, _, headers) => headers!["X-Signature"],
                "3Y7sTGE5Q7XKRi9VrQKPPcJNmkdz8YFft6tRFQzfQ4QyrKrgGSo/I5M0oHvLzL8hAW5RHkYczWQUlQf0UrtsDw==", parameters,
                new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        }

        [Test]
        public void CheckBatchOrderSignature()
        {
            // Backpack's two-order example, signed independently with the test seed.
            using var client = new BackpackRestClient();
            var authProvider = new BackpackAuthenticationProvider(new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed));
            var settings = BackpackExchange._bodyParameterSerializationSettings;
            Parameters Order(string price, string quantity) => new Parameters(settings)
            {
                { "symbol", "SOL_USDC_PERP" },
                { "side", "Bid" },
                { "orderType", "Limit" },
                { "price", price },
                { "quantity", quantity }
            };
            var batch = new Parameters(new[] { Order("141", "12"), Order("140", "11") }, settings);
            CryptoExchange.Net.Testing.TestHelpers.CheckSignature(
                (RestApiClient)client.ExchangeApi, authProvider, HttpMethod.Post, "/api/v1/orders",
                (_, _, headers) => headers!["X-Signature"],
                "RWDblIEyuTyFXbmOYgWdkRyI1iA3dE5KZum11y2WD2Rn7nxglRXh5tcKvtWPpG+NNSMyZ5kTJWpB0MqUORlhCQ==",
                batch, DateTimeOffset.FromUnixTimeMilliseconds(1750793021519).UtcDateTime);
        }

        [Test]
        public void CheckWithdrawalSignatureWithCustomWindow()
        {
            using var client = new BackpackRestClient(options => options.ReceiveWindow = TimeSpan.FromMilliseconds(12500));
            var authProvider = new BackpackAuthenticationProvider(new BackpackCredentials(RestRequestTests.TestKey, RestRequestTests.TestSeed));
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings)
            {
                { "symbol", "USDC" },
                { "address", "test-address" },
                { "quantity", "12.34" },
                { "blockchain", "Solana" },
                { "clientId", "client-1" },
                { "twoFactorToken", "000001" },
                { "autoBorrow", false },
                { "autoLendRedeem", true }
            };
            parameters.AddRaw("recipientInformation", new BackpackWithdrawalRecipientInformation(8));
            CryptoExchange.Net.Testing.TestHelpers.CheckSignature(
                (RestApiClient)client.ExchangeApi, authProvider, HttpMethod.Post, "/wapi/v1/capital/withdrawals",
                (_, _, headers) => headers!["X-Signature"],
                "fk76R8XH7Awzv28QBBPJ1V4wlOOCjju09d0/fJ6/X7U88kTTTE676lYu9wbc5LVtmbSDNykLWui0QxnWufi0DQ==",
                parameters, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        }

        [Test]
        public void ReceiveWindowIsValidatedAndCopied()
        {
            var options = new BackpackRestOptions { ReceiveWindow = TimeSpan.FromMinutes(10) };
            Assert.That(options.Set(new BackpackRestOptions()).ReceiveWindow, Is.EqualTo(TimeSpan.FromMinutes(10)));
            Assert.Throws<ArgumentOutOfRangeException>(() => options.ReceiveWindow = TimeSpan.Zero);
            Assert.Throws<ArgumentOutOfRangeException>(() => options.ReceiveWindow = TimeSpan.FromTicks(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => options.ReceiveWindow = TimeSpan.FromMilliseconds(600001));
        }

        [Test]
        public void CheckInterfaces()
        {
            CryptoExchange.Net.Testing.TestHelpers.CheckForMissingRestInterfaces<BackpackRestClient>();
            CryptoExchange.Net.Testing.TestHelpers.CheckForMissingSocketInterfaces<BackpackSocketClient>();
        }

#warning TODO

        [Test]
        public void TestRestSpotSharedApiDiscoveryMatchesAggregate()
        {
            //var (missingOptions, missingInterfaces) = CryptoExchange.Net.Testing.TestHelpers.ValidateSharedApi(new BackpackRestClient().SpotApi.SharedApi);

            //Assert.That(missingOptions, Is.Empty);
            //Assert.That(missingInterfaces, Is.Empty);
        }

        [Test]
        public void TestSocketSpotSharedApiDiscoveryMatchesAggregate()
        {
            //var (missingOptions, missingInterfaces) = CryptoExchange.Net.Testing.TestHelpers.ValidateSharedApi(new BackpackRestClient().SpotApi.SharedApi);

            //Assert.That(missingOptions, Is.Empty);
            //Assert.That(missingInterfaces, Is.Empty);
        }

        [Test]
        public void TestSpotRestSharedApiDoesntHaveUnsupportedCapabilities()
        {
            //var unsupported = CryptoExchange.Net.Testing.TestHelpers.ValidateUnsupportedCapabilities(new BackpackRestClient().SpotApi.SharedApi);

            //Assert.That(unsupported, Is.Empty);
        }

        [Test]
        public void TestSpotSocketSharedApiDoesntHaveUnsupportedCapabilities()
        {
            //var unsupported = CryptoExchange.Net.Testing.TestHelpers.ValidateUnsupportedCapabilities(new BackpackRestClient().SpotApi.SharedApi);

            //Assert.That(unsupported, Is.Empty);
        }
    }
}
