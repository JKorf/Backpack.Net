# Backpack.Net console examples

Each C# file is a complete `Program.cs`. Running a program connects to Backpack's live API. All five use public data by default. None submits an order or changes account settings when run as written.

| Program | What it shows |
| --- | --- |
| [Unified quickstart](01-unified-quickstart.cs) | Look up `SOL_USDC`, inspect price and quantity increments, and read the ticker. Add `--private` for balances and open spot orders. |
| [Derivatives](02-derivatives.cs) | Format `SOL_USDC_PERP`, read mark price, funding rate and open interest, and use `--private` for open positions and funding payments. |
| [WebSocket](03-websocket.cs) | Watch spot and perpetual best bids and asks for 30 seconds. Add `--private` for account-wide order and trade updates. Press Ctrl+C to stop early. |
| [Multi-exchange](04-multi-exchange.cs) | Pass Backpack's Shared API V2 REST and socket clients to portable ticker functions. The example uses only Backpack and watches spot updates for 15 seconds. |
| [Error handling](05-error-handling.cs) | Retry transient public reads, check price and quantity filters, and inspect individual batch results. Pass a spot symbol as the first argument to change the preview. |

## Run one program

From the repository root in PowerShell, create a separate console project using the .NET 11 SDK. The local Backpack.Net project expects CryptoExchange.Net in a sibling checkout.

```powershell
dotnet new console -o ../BackpackQuickstart -f net11.0
dotnet add ../BackpackQuickstart/BackpackQuickstart.csproj reference ./Backpack.Net/Backpack.Net.csproj
Copy-Item ./Examples/ai-friendly/01-unified-quickstart.cs ../BackpackQuickstart/Program.cs
dotnet run --project ../BackpackQuickstart
```

To switch examples, copy the desired file over the sample project's `Program.cs`. Keep only one top-level program in the project. For a published version with the same API, use `dotnet add package BackpackExchange.Net` in a fresh console project in place of the project reference.

## Optional account reads

Examples 01–03 read credentials only when you pass `--private`. Use a read-only key and supply both environment variables through your shell or secret manager.

| Variable | Value |
| --- | --- |
| `BACKPACK_API_KEY` | Base64-encoded Ed25519 public key |
| `BACKPACK_API_SECRET` | Base64-encoded 32-byte Ed25519 private seed |

```powershell
dotnet run --project ../BackpackQuickstart -- --private
```

Authenticated calls require .NET 8 or later. Private output can include balances, positions and order IDs. Keep it out of public logs.

**Live order helper** — Example 01 defines `LiveOrderExample.PlaceAndCancelAsync` for reference. Neither the default run nor `--private` calls it. Calling it yourself with trading permissions places a real post-only buy order and attempts to cancel it if open. The order can trade before cancellation. An accepted cancellation can return no order data. Check open orders and history before assuming the final state.

## Compile without contacting Backpack

The [example compilation test](../../Backpack.Net.UnitTests/AiExampleCompileTests.cs) builds every program independently without running it.

```powershell
dotnet test Backpack.Net.UnitTests/Backpack.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```
