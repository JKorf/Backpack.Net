# Operational considerations

## Credentials and environments

Clients default to `BackpackEnvironment.Live`. Use public endpoints for market data and read-only permissions for account monitoring. Verify custom endpoints before supplying credentials. Keep seeds, two-factor tokens, signatures and account data out of source control and logs. Keep separate accounts on separate clients.

For private REST and socket calls, check [credential encoding](usage.md#authentication), account permissions and clock synchronization. The REST `ReceiveWindow` defaults to five seconds and accepts whole milliseconds from 1 to 600000. Socket subscriptions sign with a separate five-second window.

## Orders

Confirm the symbol, `OrderBookStatus` and current filters. Use decimal multiples of `Filters.Price.TickQuantity` and `Filters.Quantity.StepQuantity`. Recheck minimums, maximums and applicable price bands after rounding. Missing prices can be null.

Use a base quantity and positive price for a limit order. For a market order, choose either `quantity` or `quoteQuantity` and omit the price. Check automatic borrowing, repayment, lending and redemption flags. A post-only order can trade after it rests on the book.

Keep exchange order IDs as strings. Optional numeric order client IDs must fit an unsigned 32-bit integer. Record the client ID before submission when you need durable correlation. Reusing an ID does not guarantee idempotency.

## Positions and account scope

Spot and perpetual trading share balances. Available, locked and staked quantities are distinct. The leverage limit applies to the whole account. To reduce a position, verify its current signed net quantity, use the opposite side and set `reduceOnly: true`. Recheck exposure after partial trades.

For withdrawals, verify the asset, exact network string, amount, address, fees and required recipient information. Use `GetAssetsAsync` to inspect token metadata. Shared withdrawals reject address tags. Never omit a required tag to fit a request.

## Batch outcomes and uncertain submissions

- `PlaceMultipleOrdersAsync` returns `HttpResult<CallResult<BackpackOrder>[]>`. Check each item's `Success` and `Error` before using its order ID. Replaying a whole batch can duplicate successful orders.
- Scope cancellations carefully. Omitting `symbol` from `CancelAllOrdersAsync` can affect multiple markets. A successful cancellation with no body needs follow-up. Check open orders, history and user trades for intervening trades.
- Bound retries of transient public reads and honor cancellation. After a timeout or lost response to a write, reconcile order, transfer or account state before deciding whether to resubmit. Canceling a local wait leaves exchange state uncertain.

## Stream recovery

A balance update replaces one asset's quantities. An initial position snapshot describes one position. A closed position can omit net quantity. Keep cumulative `ExecutedQuantity` separate from the latest `TradeQuantity`.

After a disconnect, refresh account state from REST and deduplicate trades. For incremental depth, apply absolute quantities, remove zero levels and resynchronize on sequence gaps. Prefer the [local order book factory](api-surfaces.md#environments-and-helpers) for a maintained book.
