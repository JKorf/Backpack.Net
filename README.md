# ![Backpack.Net](https://raw.githubusercontent.com/JKorf/Backpack.Net/main/Backpack.Net/Icon/icon.png) Backpack.Net

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/Backpack.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/Backpack.Net/actions/workflows/dotnet.yml) ![License](https://img.shields.io/github/license/JKorf/Backpack.Net?style=for-the-badge)
![Since](https://img.shields.io/badge/since-2026-brightgreen?style=for-the-badge)

[![Docs](https://img.shields.io/badge/Docs-Backpack.Net-1b7f50?style=for-the-badge)](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Backpack.Net)

Backpack.Net is a strongly typed .NET client for the [Backpack Exchange REST and WebSocket APIs](https://docs.backpack.exchange/). It supports spot and perpetual markets through a single `ExchangeApi`.

## Features

- Typed models and enums for market data, trading, balances, transfers, borrowing and lending
- Public and private WebSocket streams with automatic reconnection
- Client-side rate limiting, logging and dependency injection
- Local order books and trackers for trades, candles and account data
- Separate clients for multiple accounts and support for custom endpoints
- Multi-exchange integrations through CryptoExchange.Net Shared API V2
- Native AOT support

## Documentation

The [Backpack.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Backpack.Net) is the main resource for installing, configuring, and using the library.

| Resource | Description |
|--|--|
| [Client guide](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Backpack.Net) | Installation, REST and WebSocket clients, authentication, dependency injection, error handling, and advanced features |
| [Examples](https://cryptoexchange.jkorf.dev/docs/exchange-clients/examples?library=Backpack.Net) | Common REST and WebSocket operations |
| [API reference](https://cryptoexchange.jkorf.dev/docs/exchange-clients/reference?library=Backpack.Net) | Client interfaces, methods, and properties |
| [Shared API guide](https://cryptoexchange.jkorf.dev/docs/shared-api) | Common interfaces and models for working with multiple exchanges |

## Supported frameworks

| Target | Public REST and WebSocket data | Authenticated operations |
| --- | --- | --- |
| .NET 8, 9, 10 and 11 | Yes | Yes |
| .NET Standard 2.0 and 2.1 | Yes | No |

Private REST calls and private WebSocket subscriptions require Ed25519 signing. The .NET Standard builds throw `PlatformNotSupportedException` for these operations.

## Install the library

### NuGet 
[![NuGet version](https://img.shields.io/nuget/v/BackpackExchange.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/BackpackExchange.Net)  [![Nuget downloads](https://img.shields.io/nuget/dt/BackpackExchange.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/BackpackExchange.Net)

	dotnet add package BackpackExchange.Net
	
### GitHub packages
Backpack.Net is available on [GitHub packages](https://github.com/JKorf/Backpack.Net/pkgs/nuget/BackpackExchange.Net). You'll need to add `https://nuget.pkg.github.com/JKorf/index.json` as a NuGet package source.

### Download release
[![GitHub Release](https://img.shields.io/github/v/release/JKorf/Backpack.Net.Net?style=for-the-badge&label=GitHub)](https://github.com/JKorf/Backpack.Net/releases)

The NuGet package files are added along side the source with the latest GitHub release which can found [here](https://github.com/JKorf/Backpack.Net/releases).

## How to use
*Basic request:* 
```csharp
// Get the ETH/USDC ticker via rest request
var restClient = new BackpackRestClient();
var tickerResult = await restClient.ExchangeApi.ExchangeData.GetTickerAsync("ETH_USDC");
var lastPrice = tickerResult.Data.LastPrice;
```

*Place order:*
```csharp
var restClient = new BackpackRestClient(opts => {
	opts.ApiCredentials = new BackpackCredentials("APIKEY", "APISECRET");
});

// Place Limit order to go long 0.1 for ETH at 2000
var orderResult = await restClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH_USDC_PERP",
    OrderSide.Buy,
    OrderType.Limit,
    0.1m,
    2000
    );
```

*WebSocket subscription:* 
```csharp
// Subscribe to ETH/USDC ticker updates via the websocket API
var socketClient = new BackpackSocketClient();
var tickerSubscriptionResult = socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync("ETH_USDC", (update) => 
{
  var lastPrice = update.Data.LastPrice;
});
```

For more examples and explanations, continue with the [Backpack.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Backpack.Net) or browse the [compilable repository examples](https://github.com/JKorf/Backpack.Net/tree/main/Examples).

```csharp
var restClient = new BackpackRestClient(opts => {
	opts.ApiCredentials = new BackpackCredentials("APIKEY", "APISECRET");
});

// Place Limit order to go long 0.1 for ETH at 2000
var orderResult = await restClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH_USDC_PERP",
    OrderSide.Buy,
    OrderType.Limit,
    0.1m,
    2000
    );
```

*WebSocket subscription:* 
```csharp
// Subscribe to ETH/USDC ticker updates via the websocket API
var socketClient = new BackpackSocketClient();
var tickerSubscriptionResult = socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync("ETH_USDC", (update) => 
{
  var lastPrice = update.Data.LastPrice;
});
```

For more examples and explanations, continue with the [Backpack.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=Backpack.Net) or browse the [compilable repository examples](https://github.com/JKorf/Backpack.Net/tree/main/Examples).

## AI / LLM documentation

- [Consumer skill](.claude/skills/Backpack-net/SKILL.md): library usage and API references.
- [Repository development](AGENTS.md): implementation and validation instructions.
- [Documentation index](llms.txt): local discovery links.
- [Compilable examples](Examples/ai-friendly/): complete consumer programs.

## Shared / unified API

The CryptoExchange.Net [Shared API V2](https://cryptoexchange.jkorf.dev/docs/shared-api) provides exchange-agnostic interfaces and models for common operations such as retrieving tickers, order books and balances, placing orders, and subscribing to market updates.

V2 uses a strict interface per capability. The `SharedApi` property on each Backpack API surface therefore exposes only the operations or subscriptions that surface actually supports. `IBackpackSharedApiClient` groups the `Rest` and `Socket` surfaces for dependency injection and runtime capability lookup.

### Access a strict capability

```csharp
using CryptoExchange.Net.SharedApis;
using Backpack.Net.Clients;

using var restClient = new BackpackRestClient();
IGetTickerRest tickerClient = restClient.ExchangeApi.SharedApi;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDC");
var result = await tickerClient.GetTickerAsync(
    new GetTickerRequest(symbol));

if (!result.Success)
{
    Console.WriteLine(result.Error);
    return;
}

Console.WriteLine(result.Data.LastPrice?.ToString() ?? "No last trade available");
```

### Dependency injection

Register `services.AddBackpack()` in an existing host. Inject `IBackpackRestClient`, `IBackpackSocketClient` or `IBackpackSharedApiClient`. For dynamic capability lookup, check the resolution before using its `Capability` property.

```csharp
using Backpack.Net.Interfaces.Clients;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.DependencyInjection;

using var services = new ServiceCollection().AddLogging().AddBackpack().BuildServiceProvider();
var shared = services.GetRequiredService<IBackpackSharedApiClient>();
var resolution = shared.GetCapability<IGetTickerRest>(TradingMode.Spot);
if (resolution is null)
    return;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDC");
var ticker = await resolution.Capability.GetTickerAsync(new GetTickerRequest(symbol));
if (ticker.Success)
    Console.WriteLine(ticker.Data.LastPrice?.ToString() ?? "No last trade available");
else
    Console.Error.WriteLine(ticker.Error);
```

## CryptoExchange.Net

Backpack.Net uses [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net). These clients follow the same conventions.

|Exchange|Repository|NuGet|
|--|--|--|
|Aster|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|
|Binance|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![NuGet version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|
|BingX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![NuGet version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|
|Bitfinex|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![NuGet version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|
|Bitget|[JKorf/Bitget.Net](https://github.com/JKorf/Bitget.Net)|[![NuGet version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Bitget.Net)|
|BitMart|[JKorf/BitMart.Net](https://github.com/JKorf/BitMart.Net)|[![NuGet version](https://img.shields.io/nuget/v/BitMart.net.svg?style=flat-square)](https://www.nuget.org/packages/BitMart.Net)|
|BitMEX|[JKorf/BitMEX.Net](https://github.com/JKorf/BitMEX.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.BitMEX.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.BitMEX.Net)|
|Bitstamp|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![NuGet version](https://img.shields.io/nuget/v/Bitstamp.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|
|Bitunix|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![NuGet version](https://img.shields.io/nuget/v/Bitunix.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|
|Bitvavo|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|
|BloFin|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![NuGet version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|
|Bybit|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![NuGet version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|
|Coinbase|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.Coinbase.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|
|CoinEx|[JKorf/CoinEx.Net](https://github.com/JKorf/CoinEx.Net)|[![NuGet version](https://img.shields.io/nuget/v/CoinEx.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinEx.Net)|
|CoinGecko|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![NuGet version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|
|CoinW|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![NuGet version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|
|Crypto.com|[JKorf/CryptoCom.Net](https://github.com/JKorf/CryptoCom.Net)|[![NuGet version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=flat-square)](https://www.nuget.org/packages/CryptoCom.Net)|
|DeepCoin|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![NuGet version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![NuGet version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|HTX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.HTX.net.svg?style=flat-square)](https://www.nuget.org/packages/Jkorf.HTX.Net)|
|HyperLiquid|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![NuGet version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|
|Kraken|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![NuGet version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|
|Kucoin|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![NuGet version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|
|LBank|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![NuGet version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|
|Lighter|[JKorf/Lighter.Net](https://github.com/JKorf/Lighter.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Lighter.Net)|
|Mexc|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![NuGet version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|
|OKX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![NuGet version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|
|Pionex|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![NuGet version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|
|Polymarket|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![NuGet version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|
|Tapbit|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![NuGet version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|
|Toobit|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![NuGet version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|
|Upbit|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![NuGet version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|
|Weex|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![NuGet version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|
|WhiteBit|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![NuGet version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|
|XT|[JKorf/XT.Net](https://github.com/JKorf/XT.Net)|[![NuGet version](https://img.shields.io/nuget/v/XT.net.svg?style=flat-square)](https://www.nuget.org/packages/XT.Net)|

[CryptoClients.Net](https://github.com/JKorf/CryptoClients.Net) combines multiple exchange clients in one package.

## Discord

[![Discord](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)

Join the [Discord server](https://discord.gg/MSpeEtSY8t) for questions and discussion about CryptoExchange.Net and its exchange clients.

## Supported functionality

### REST
|API|Supported|Location|
|--|--:|--|
|Assets|✓|`restClient.ExchangeApi.ExchangeData`|
|Borrow/lend markets|✓|`restClient.ExchangeApi.ExchangeData`|
|Markets|✓|`restClient.ExchangeApi.ExchangeData`|
|Futures|✓|`restClient.ExchangeApi.ExchangeData`|
|Stocks|✓|`restClient.ExchangeApi.ExchangeData`|
|System|✓|`restClient.ExchangeApi.ExchangeData`|
|Trades|✓|`restClient.ExchangeApi.ExchangeData`|
|Account|✓|`restClient.ExchangeApi.Account`|
|Borrow/lend|✓|`restClient.ExchangeApi.Account`|
|Capital|✓|`restClient.ExchangeApi.Account`|
|Order|✓|`restClient.ExchangeApi.Trading`|
|Positions|✓|`restClient.ExchangeApi.Trading`|
|RFQ requests and quotes|X||

### WebSocket
|API|Supported|Location|
|--|--:|--|
|Private streams|✓|`socketClient.ExchangeApi`|
|Public streams|✓|`socketClient.ExchangeApi`|

## Support the project
Any support is greatly appreciated.

### Donate
For a one-time donation, use the address below. For another currency or network, send me a message.

**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd

### Sponsor
Support the project through [GitHub Sponsors](https://github.com/sponsors/JKorf).

## Disclaimer

Backpack.Net is developed with care, and efforts are made to address issues as they’re discovered. Bugs can still occur. To the extent permitted by applicable law, no responsibility is accepted for any loss of funds arising from use of the library.

Backpack.Net may include a default client reference on supported order requests. Backpack may use this reference to provide compensation that supports ongoing development and maintenance. The reference serves as attribution at no additional cost to you.

## Release notes
* Version 1.0.2 - 25 Dec 2026
    * Updated CryptoExchange.Net to v13.10.1
    * Updated client reference logic

* Version 1.0.1 - 23 Dec 2026
    * Update error handling of GetTickerAysnc with unknown symbol

* Version 1.0.0 - 17 Dec 2026
    Initial release
