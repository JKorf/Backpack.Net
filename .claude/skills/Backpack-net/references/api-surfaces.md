# API surfaces

## Client roots and symbols

`client` is a `BackpackRestClient` and `socketClient` is a `BackpackSocketClient`. Inject `IBackpackRestClient` or `IBackpackSocketClient` from `Backpack.Net.Interfaces.Clients`. Both expose `ExchangeApi` for spot and derivatives. REST groups are `ExchangeData`, `Account` and `Trading`. WebSockets provide subscriptions. Submit and cancel orders through REST.

Use `GetSymbolsAsync` to find exact names. `BackpackExchange.FormatSymbol("SOL", "USDC", TradingMode.Spot)` produces `SOL_USDC`. Use `TradingMode.PerpetualLinear` for `SOL_USDC_PERP`. Native REST filters use `SymbolType.Spot` or `SymbolType.Perpetual`. Native enums live in `Backpack.Net.Enums` and models in `Backpack.Net.Objects.Models`.

The tables show representative calls with caller-supplied variables. Use named arguments for optional flags, filters and `ct`. Pass UTC `DateTime` values directly. REST calls return `HttpResult<T>` or `HttpResult`. Check `Success` before reading `Data`.

## Exchange Data REST

Public reads require no credentials.

| User intent | Backpack.Net member |
| --- | --- |
| Ping the API | `client.ExchangeApi.ExchangeData.PingAsync()` |
| Check service status | `client.ExchangeApi.ExchangeData.GetSystemStatusAsync()` |
| Get server time | `client.ExchangeApi.ExchangeData.GetServerTimeAsync()` |
| Find assets and supported networks | `client.ExchangeApi.ExchangeData.GetAssetsAsync()` |
| Get wallet metadata | `client.ExchangeApi.ExchangeData.GetWalletsAsync()` |
| Get public collateral definitions | `client.ExchangeApi.ExchangeData.GetCollateralAsync()` |
| List spot symbols | `client.ExchangeApi.ExchangeData.GetSymbolsAsync(SymbolType.Spot)` |
| Inspect a symbol and its filters | `client.ExchangeApi.ExchangeData.GetSymbolAsync("SOL_USDC")` |
| Get one ticker | `client.ExchangeApi.ExchangeData.GetTickerAsync("SOL_USDC")` |
| Get perpetual tickers | `client.ExchangeApi.ExchangeData.GetTickersAsync(new[] { SymbolType.Perpetual })` |
| Get an order book snapshot | `client.ExchangeApi.ExchangeData.GetOrderBookAsync(symbol, limit: 50)` |
| Get recent public trades | `client.ExchangeApi.ExchangeData.GetRecentTradesAsync(symbol)` |
| Page through historical trades | `client.ExchangeApi.ExchangeData.GetHistoricalTradesAsync(symbol, limit: 100, offset: 0)` |
| Get candles | `client.ExchangeApi.ExchangeData.GetKlinesAsync(symbol, KlineInterval.OneHour, startTime, endTime: endTime)` |
| Read mark, index and current funding data | `client.ExchangeApi.ExchangeData.GetMarkPricesAsync(SymbolType.Perpetual, "SOL_USDC_PERP")` |
| Read open interest | `client.ExchangeApi.ExchangeData.GetOpenInterestAsync(symbol: "SOL_USDC_PERP")` |
| Get historical funding rates | `client.ExchangeApi.ExchangeData.GetFundingRatesAsync("SOL_USDC_PERP")` |
| List borrow and lend markets | `client.ExchangeApi.ExchangeData.GetBorrowLendSymbolsAsync()` |
| Get borrow and lend rates over time | `client.ExchangeApi.ExchangeData.GetBorrowLendHistoryAsync(BorrowLendInterval.OneDay, asset)` |
| Get annual percentage yields | `client.ExchangeApi.ExchangeData.GetApyRatesAsync()` |
| Check stock sessions and holidays | `client.ExchangeApi.ExchangeData.GetStockSessionsAsync()`, `client.ExchangeApi.ExchangeData.GetStockHolidaysAsync()` |
| List securities | `client.ExchangeApi.ExchangeData.GetSecuritiesAsync()` |
| Request an indicative stock quote | `client.ExchangeApi.ExchangeData.GetStockIndicativeQuoteAsync(symbol, OrderSide.Buy, quantity)` |
| Check corporate actions | `client.ExchangeApi.ExchangeData.GetStockCorporateActionsAsync(symbol)` |

`GetMarkPricesAsync` and `GetOpenInterestAsync` return arrays even with a symbol filter. Index price, funding rate and next funding time can be absent. For candles choose `KlinePriceType.Last`, `Mark` or `Index`. Empty candles can have missing OHLC values.

## Account REST

Use an [authenticated client](usage.md#authentication). Account settings and transfers can change live account state.

| User intent | Backpack.Net member |
| --- | --- |
| Get settings, fee rates and leverage limit | `client.ExchangeApi.Account.GetAccountAsync()` |
| Change the account leverage limit | `client.ExchangeApi.Account.UpdateAccountAsync(leverageLimit: leverage)` |
| Get available, locked and staked balances | `client.ExchangeApi.Account.GetBalancesAsync()` |
| Get account collateral | `client.ExchangeApi.Account.GetCollateralAsync()` |
| Check borrow capacity | `client.ExchangeApi.Account.GetMaxBorrowQuantityAsync(asset)` |
| Estimate maximum order quantity | `client.ExchangeApi.Account.GetMaxOrderQuantityAsync(symbol, side, price: price)` |
| Check withdrawal capacity | `client.ExchangeApi.Account.GetMaxWithdrawalQuantityAsync(asset)` |
| Get a network deposit address | `client.ExchangeApi.Account.GetDepositAddressAsync(network)` |
| Get deposit history | `client.ExchangeApi.Account.GetDepositsAsync(transactionHash: hash)` |
| Request a withdrawal | `client.ExchangeApi.Account.WithdrawAsync(asset, quantity, address, network)` |
| Find withdrawals by client ID | `client.ExchangeApi.Account.GetWithdrawalsAsync(clientId: withdrawalClientId)` |
| Convert dust and inspect conversions | `client.ExchangeApi.Account.ConvertDustAsync(asset)`, `client.ExchangeApi.Account.GetDustConversionHistoryAsync(asset)` |
| Get settlement history | `client.ExchangeApi.Account.GetSettlementHistoryAsync()` |
| Get actual funding credits and debits | `client.ExchangeApi.Account.GetFundingPaymentsAsync(symbol)` |
| Inspect borrow and lend positions | `client.ExchangeApi.Account.GetBorrowLendPositionsAsync()` |
| Estimate liquidation price | `client.ExchangeApi.Account.GetEstimatedLiquidationPriceAsync(asset, side, quantity)` |
| Borrow or lend an asset | `client.ExchangeApi.Account.ExecuteBorrowLendAsync(asset, side, quantity)` |
| Find borrow movements | `client.ExchangeApi.Account.GetBorrowHistoryAsync(asset: asset)` |
| Get interest payments | `client.ExchangeApi.Account.GetInterestHistoryAsync(asset: asset)` |
| Get borrow position history | `client.ExchangeApi.Account.GetBorrowPositionHistoryAsync(asset: asset)` |

Use `BorrowLendSide.Borrow` or `BorrowLendSide.Lend` for borrow and lend operations. Funding payments are positive for credits and negative for debits. Network names and withdrawal client IDs are strings.

## Trading REST

| User intent | Backpack.Net member |
| --- | --- |
| Place a limit order | `client.ExchangeApi.Trading.PlaceOrderAsync(symbol, OrderSide.Buy, OrderType.Limit, quantity: quantity, price: price)` |
| Submit 1–50 orders | `client.ExchangeApi.Trading.PlaceMultipleOrdersAsync(orders)` |
| Find an active order | `client.ExchangeApi.Trading.GetOpenOrderAsync(symbol, orderId: id)` |
| List active orders | `client.ExchangeApi.Trading.GetOpenOrdersAsync(symbol: symbol)` |
| Cancel by numeric client ID | `client.ExchangeApi.Trading.CancelOrderAsync(symbol, clientId: clientId)` |
| Cancel orders for one symbol | `client.ExchangeApi.Trading.CancelAllOrdersAsync(symbol)` |
| Check order history | `client.ExchangeApi.Trading.GetOrderHistoryAsync(symbol: symbol, orderId: id)` |
| Get individual trades for an order | `client.ExchangeApi.Trading.GetUserTradesAsync(symbol: symbol, orderId: id)` |
| Read open perpetual positions | `client.ExchangeApi.Trading.GetOpenPositionsAsync(SymbolType.Perpetual, symbol)` |
| Get position history | `client.ExchangeApi.Trading.GetPositionHistoryAsync(new[] { SymbolType.Perpetual }, symbol)` |

Supply exactly one of `orderId` and `clientId` to `GetOpenOrderAsync` or `CancelOrderAsync`. Both cancellation methods allow an empty success body. For batches, pass `IEnumerable<BackpackOrderRequest>` and inspect every nested result. See [order checks](safety.md#orders).

## Public WebSocket

Use a single symbol or an `IEnumerable<string>` with 1–1000 nonblank entries. The client deduplicates symbol names. Each method returns `WebSocketResult<UpdateSubscription>` and delivers `DataEvent<T>` to its handler. See [subscription cleanup](usage.md#websocket-lifecycle).

| User intent | Backpack.Net member |
| --- | --- |
| Best bid and ask | `socketClient.ExchangeApi.SubscribeToBookTickerUpdatesAsync(symbol, handler)` |
| Incremental depth | `socketClient.ExchangeApi.SubscribeToOrderBookUpdatesAsync(symbol, handler, interval: DepthInterval.OneSecond)` |
| Public trades | `socketClient.ExchangeApi.SubscribeToTradeUpdatesAsync(symbol, handler)` |
| Rolling ticker | `socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync(symbol, handler)` |
| Candles | `socketClient.ExchangeApi.SubscribeToKlineUpdatesAsync(symbol, KlineInterval.OneMinute, handler)` |
| Liquidations | `socketClient.ExchangeApi.SubscribeToLiquidationUpdatesAsync(symbol, handler)` |
| Mark price, index price and funding | `socketClient.ExchangeApi.SubscribeToMarkPriceUpdatesAsync(symbol, handler)` |
| Open interest | `socketClient.ExchangeApi.SubscribeToOpenInterestUpdatesAsync(symbol, handler)` |
| External ticker | `socketClient.ExchangeApi.SubscribeToExternalTickerUpdatesAsync(symbol, handler)` |
| External candles | `socketClient.ExchangeApi.SubscribeToExternalKlineUpdatesAsync(symbol, KlineInterval.OneMinute, handler)` |
| Stock prices | `socketClient.ExchangeApi.SubscribeToStockPriceUpdatesAsync("BRK.B", handler)` |
| Indicative stock quotes | `socketClient.ExchangeApi.SubscribeToStockIndicativeQuoteUpdatesAsync("0700.HK", handler)` |

External candles exclude `KlineInterval.OneSecond`. For depth, `BackpackOrderBookUpdate` carries `FirstUpdateId`, `LastUpdateId` and the changed levels. The REST snapshot provides `LastUpdateId`.

## Private WebSocket

Configure credentials on the socket client. The client signs each private subscription. Omit the symbol to subscribe account-wide. All except balances also accept a symbol or a collection of symbols before the handler.

| User intent | Backpack.Net member |
| --- | --- |
| Absolute balance changes by asset | `socketClient.ExchangeApi.SubscribeToBalanceUpdatesAsync(handler)` |
| Funding payments for a symbol | `socketClient.ExchangeApi.SubscribeToFundingPaymentUpdatesAsync(symbol, handler)` |
| All account orders and trades | `socketClient.ExchangeApi.SubscribeToOrderUpdatesAsync(handler)` |
| Initial positions and later changes | `socketClient.ExchangeApi.SubscribeToPositionUpdatesAsync(handler)` |
| Requests for quote and own quotes | `socketClient.ExchangeApi.SubscribeToRfqUpdatesAsync(handler)` |
| Open requests for authorized quoters | `socketClient.ExchangeApi.SubscribeToActiveRfqUpdatesAsync(handler)` |

`BackpackOrderUpdate` carries trade details on `StreamEventType.OrderTrade`. Initial `BackpackPositionUpdate` messages can have a null event type and `SocketUpdateType.Snapshot`. Symbol-filtered RFQ updates omit updates to your own quotes. Both RFQ feeds use `BackpackRfqUpdate`.

## Shared API V2

Use `client.ExchangeApi.SharedApi` and `socketClient.ExchangeApi.SharedApi`. The DI aggregate `IBackpackSharedApiClient` exposes `Rest` and `Socket`. Supported modes are `TradingMode.Spot` and `TradingMode.PerpetualLinear`.

| Intent | Capability interfaces |
| --- | --- |
| Symbols and tickers | `IGetSpotSymbolsRest`, `IGetFuturesSymbolsRest`, `IGetTickerRest`, `IGetAllTickersRest` |
| Order book and trades | `IGetOrderBookRest`, `IGetRecentTradesRest`, `IGetTradeHistoryRest` |
| Mark and index prices | `IGetMarkPriceRest`, `IGetAllMarkPricesRest`, `IGetIndexPriceRest`, `IGetAllIndexPricesRest` |
| Funding and open interest | `IGetFundingInfoRest`, `IGetOpenInterestRest`, `IGetFundingRateHistoryRest`, `IGetUserFundingHistoryRest` |
| Candles | `IGetKlinesRest`, `IGetMarkPriceKlinesRest`, `IGetIndexPriceKlinesRest` |
| Assets, balances and fees | `IGetAllAssetsRest`, `IGetBalancesRest`, `IGetFeesRest` |
| Transfers | `IGetDepositAddressesRest`, `IWithdrawRest`, `IGetDepositHistoryRest`, `IGetWithdrawalHistoryRest` |
| Positions and leverage | `IGetPositionsRest`, `IGetLeverageRest`, `ISetLeverageRest` |
| Spot lookup and cancellation | `IGetSpotOrderRest`, `ICancelSpotOrderRest`, `IGetSpotOrderByClientOrderIdRest`, `ICancelSpotOrderByClientOrderIdRest`, `ICancelAllSpotSymbolOrdersRest` |
| Spot orders and trades | `IGetOpenSpotOrdersRest`, `IGetClosedSpotOrdersRest`, `IGetSpotOrderTradesRest`, `IGetSpotUserTradeHistoryRest` |
| Spot placement | `IPlaceSpotOrderRest`, `IPlaceMultipleSpotOrdersRest` |
| Futures lookup and cancellation | `IGetFuturesOrderRest`, `ICancelFuturesOrderRest`, `IGetFuturesOrderByClientOrderIdRest`, `ICancelFuturesOrderByClientOrderIdRest`, `ICancelAllFuturesSymbolOrdersRest` |
| Futures orders and trades | `IGetOpenFuturesOrdersRest`, `IGetClosedFuturesOrdersRest`, `IGetFuturesOrderTradesRest`, `IGetFuturesUserTradeHistoryRest` |
| Futures placement | `IPlaceFuturesOrderRest`, `IPlaceMultipleFuturesOrdersRest` |
| Market subscriptions | `ISubscribeBookTickerSocket`, `ISubscribeIncrementalOrderBookSocket`, `ISubscribeKlinesSocket`, `ISubscribeTickerSocket`, `ISubscribeTradesSocket` |
| Futures data subscriptions | `ISubscribeMarkPriceSocket`, `ISubscribeIndexPriceSocket`, `ISubscribeFundingInfoSocket` |
| Account subscriptions | `ISubscribeBalancesSocket`, `ISubscribePositionsSocket`, `ISubscribeSpotOrdersSocket`, `ISubscribeFuturesOrdersSocket` |

For runtime selection, call `GetCapability<IGetTickerRest>(TradingMode.Spot)` on the aggregate. Check for null before reading `Options` or calling methods on `Capability`. See [dependency injection](usage.md#dependency-injection).

### Catalogs, quantities and prerequisites

- Call `GetSpotSymbolsAsync(new GetSymbolsRequest())` or `GetFuturesSymbolsAsync(new GetSymbolsRequest())` successfully before reading `SpotSymbolCatalog` or `FuturesSymbolCatalog`. Symbol support and base-asset helpers can populate the cache on first use and return `ExchangeCallResult<T>`.
- Shared limit and maker-only orders take base quantities. Market orders accept either a base or a quote quantity. The order adapters reject contract quantities. Both order books report base quantities. Open interest uses contracts.
- `SharedOrderType.LimitMaker` maps to a post-only limit order. Shared futures orders accept `ReduceOnly`, `StopLossPrice` and `TakeProfitPrice`. They reject per-order leverage, margin mode and position side. `SetLeverageAsync` changes the account limit.
- Pass numeric client order IDs as decimal strings. Lookup by client ID only checks open orders. Exchange ID lookup falls back to history on `RESOURCE_NOT_FOUND`. Use the regular order methods for trigger orders. Shared cancellation of all orders requires a symbol.
- Select a single asset from `GetAllAssetsAsync`. Deposit addresses and withdrawals require a network. Shared withdrawals reject address tags. Asset filtering on transfer history happens per page. Follow [pagination](usage.md#pagination) even when a filtered page is empty.
- Shared REST and socket candles skip incomplete prices. Shared book ticker prices use zero for an absent side. Native book tickers preserve nulls. Shared order updates expose individual trades through `LastTrade`.
- Native account fee rates use basis points. Shared fees and shared ticker price changes are percentages.

## Environments and helpers

`BackpackEnvironment.Live` is the only built-in environment. `BackpackEnvironment.CreateCustom(name, spotRestAddress, spotSocketStreamsAddress)` accepts caller-supplied endpoints for both transports. Verify the destination before providing credentials.

- `services.AddBackpack()` registers `IClientOrderBookFactory`. Create a maintained local order book with a `SharedSymbol` and optional depth. The book combines a REST snapshot with incremental updates.
- `IBackpackTrackerFactory` creates trade, kline, spot user data and futures user data trackers. Check `CanCreateKlineTracker` for interval support. Private trackers need credentials.
- `IBackpackUserClientProvider` supplies REST and socket clients per user identifier. Keep identifiers distinct across accounts and use `ClearUserClients` when retiring a user's clients.

In a source checkout, see the [client interfaces](../../../../Backpack.Net/Interfaces/Clients/), [order book factory](../../../../Backpack.Net/SymbolOrderBooks/) and [tracker factory](../../../../Backpack.Net/BackpackTrackerFactory.cs).
