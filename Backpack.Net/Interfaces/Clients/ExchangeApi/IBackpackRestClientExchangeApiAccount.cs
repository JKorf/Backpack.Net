using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// Account settings, fees, limits, balances, asset transfers, borrowing and lending
    /// </summary>
    /// <remarks>Authenticated requests require .NET 8 or later. The .NET Standard builds throw <see cref="System.PlatformNotSupportedException"/>.</remarks>
    public interface IBackpackRestClientExchangeApiAccount
    {
        /// <summary>
        /// Get account settings, fees and limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Account/operation/get_account" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/account<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackAccount>> GetAccountAsync(CancellationToken ct = default);

        /// <summary>
        /// Update the specified account settings
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Account/operation/update_account_settings" /><br />
        /// Endpoint:<br />
        /// PATCH /api/v1/account<br />
        /// </para>
        /// </summary>
        /// <param name="autoBorrowSettlements">["<c>autoBorrowSettlements</c>"] Borrow automatically during collateral reconciliation</param>
        /// <param name="autoLend">["<c>autoLend</c>"] Lend available balances automatically</param>
        /// <param name="autoRepayBorrows">["<c>autoRepayBorrows</c>"] Repay borrows automatically using available balances</param>
        /// <param name="leverageLimit">["<c>leverageLimit</c>"] Maximum leverage for this account</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> UpdateAccountAsync(bool? autoBorrowSettlements = null, bool? autoLend = null, bool? autoRepayBorrows = null, decimal? leverageLimit = null, CancellationToken ct = default);

        /// <summary>
        /// Get the maximum quantity that can be borrowed
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Account/operation/get_max_borrow_quantity" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/account/limits/borrow<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset name</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackMaxBorrowQuantity>> GetMaxBorrowQuantityAsync(string asset, CancellationToken ct = default);

        /// <summary>
        /// Get the maximum order quantity for a symbol and side
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Account/operation/get_max_order_quantity" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/account/limits/order<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Trading symbol</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="price">["<c>price</c>"] Limit price. Omit for a market order</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Only reduce an existing position</param>
        /// <param name="autoBorrow">["<c>autoBorrow</c>"] Allow automatic borrowing</param>
        /// <param name="autoBorrowRepay">["<c>autoBorrowRepay</c>"] Repay borrows automatically</param>
        /// <param name="autoLendRedeem">["<c>autoLendRedeem</c>"] Allow automatic redemption of lent assets</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackMaxOrderQuantity>> GetMaxOrderQuantityAsync(string symbol, OrderSide side, decimal? price = null, bool? reduceOnly = null, bool? autoBorrow = null, bool? autoBorrowRepay = null, bool? autoLendRedeem = null, CancellationToken ct = default);

        /// <summary>
        /// Get the maximum quantity that can be withdrawn
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Account/operation/get_max_withdrawal_quantity" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/account/limits/withdrawal<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset name</param>
        /// <param name="autoBorrow">["<c>autoBorrow</c>"] Allow automatic borrowing</param>
        /// <param name="autoLendRedeem">["<c>autoLendRedeem</c>"] Allow automatic redemption of lent assets</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackMaxWithdrawalQuantity>> GetMaxWithdrawalQuantityAsync(string asset, bool? autoBorrow = null, bool? autoLendRedeem = null, CancellationToken ct = default);

        /// <summary>
        /// Convert eligible dust balances to USDC
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/convert_dust" /><br />
        /// Endpoint:<br />
        /// POST /api/v1/account/convertDust<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset to convert. Omit to convert all eligible assets</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> ConvertDustAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Get available, locked and staked balances by asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_balances" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/capital<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBalance[]>> GetBalancesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get account collateral, margin and exposure
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_collateral" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/capital/collateral<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackAccountCollateral>> GetCollateralAsync(CancellationToken ct = default);

        /// <summary>
        /// Get deposit history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_deposits" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/capital/deposits<br />
        /// </para>
        /// </summary>
        /// <param name="transactionHash">["<c>transactionHash</c>"] Filter by transaction hash</param>
        /// <param name="excludePlatform">["<c>excludePlatform</c>"] Exclude deposits originating from the exchange</param>
        /// <param name="startTime">["<c>from</c>"] Earliest UTC timestamp</param>
        /// <param name="endTime">["<c>to</c>"] Latest UTC timestamp</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackDeposit[]>> GetDepositsAsync(string? transactionHash = null, bool? excludePlatform = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default);

        /// <summary>
        /// Get the deposit address for a network
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_deposit_address" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/capital/deposit/address<br />
        /// </para>
        /// </summary>
        /// <param name="network">["<c>blockchain</c>"] Network name as returned by GetAssetsAsync, for example Solana</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackDepositAddress>> GetDepositAddressAsync(string network, CancellationToken ct = default);

        /// <summary>
        /// Get withdrawal history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_withdrawals" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/capital/withdrawals<br />
        /// </para>
        /// </summary>
        /// <param name="id">["<c>id</c>"] Withdrawal ID</param>
        /// <param name="clientId">["<c>clientId</c>"] Client-supplied withdrawal ID</param>
        /// <param name="startTime">["<c>from</c>"] Earliest UTC timestamp</param>
        /// <param name="endTime">["<c>to</c>"] Latest UTC timestamp</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackWithdrawal[]>> GetWithdrawalsAsync(int? id = null, string? clientId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default);

        /// <summary>
        /// Request a withdrawal
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/request_withdrawal" /><br />
        /// Endpoint:<br />
        /// POST /wapi/v1/capital/withdrawals<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset to withdraw</param>
        /// <param name="quantity">["<c>quantity</c>"] Quantity to withdraw</param>
        /// <param name="address">["<c>address</c>"] Destination address</param>
        /// <param name="network">["<c>blockchain</c>"] Network name as returned by GetAssetsAsync, for example Solana</param>
        /// <param name="clientId">["<c>clientId</c>"] Client-supplied ID, up to 255 characters. The fulfill- prefix is reserved</param>
        /// <param name="twoFactorToken">["<c>twoFactorToken</c>"] Two-factor token when required for this address</param>
        /// <param name="autoBorrow">["<c>autoBorrow</c>"] Allow borrowing to cover the withdrawal</param>
        /// <param name="autoLendRedeem">["<c>autoLendRedeem</c>"] Allow redemption of lent assets to cover the withdrawal</param>
        /// <param name="recipientInformation">["<c>recipientInformation</c>"] Recipient details for travel rule reporting</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackWithdrawal>> WithdrawAsync(string asset, decimal quantity, string address, string network, string? clientId = null, string? twoFactorToken = null, bool? autoBorrow = null, bool? autoLendRedeem = null, BackpackWithdrawalRecipientInformation? recipientInformation = null, CancellationToken ct = default);

        /// <summary>
        /// Get dust conversion history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_dust_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/dust<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Filter by converted asset</param>
        /// <param name="id">["<c>id</c>"] Dust conversion ID</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Order of results</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackDustConversion[]>> GetDustConversionHistoryAsync(string? asset = null, long? id = null, SortDirection? sortDirection = null, int? limit = null, long? offset = null, CancellationToken ct = default);

        /// <summary>
        /// Get account settlement history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Capital/operation/get_settlement_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/settlement<br />
        /// </para>
        /// </summary>
        /// <param name="source">["<c>source</c>"] Filter by settlement source</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Order of results</param>
        /// <param name="startTime">["<c>from</c>"] Inclusive UTC start time</param>
        /// <param name="endTime">["<c>to</c>"] Exclusive UTC end time</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackSettlement[]>> GetSettlementHistoryAsync(SettlementSourceFilter? source = null, SortDirection? sortDirection = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default);

        /// <summary>
        /// Get futures funding payments
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Position/operation/get_funding_payments" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/funding<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackFundingPayment[]>> GetFundingPaymentsAsync(
            string? symbol = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open borrow and lend positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/get_borrow_lend_positions" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/borrowLend/positions<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendPosition[]>> GetBorrowLendPositionsAsync(CancellationToken ct = default);

        /// <summary>
        /// Estimate the liquidation price for a proposed borrow or lend
        /// <para>Requires an HttpClient with an authenticated Backpack exchange session. API keys alone are insufficient.</para>
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/get_borrow_lend_estimated_liquidation_price" /><br />
        /// Endpoint:<br />
        /// GET /api/v1/borrowLend/position/liquidationPrice<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>borrow.symbol</c>"] Asset name</param>
        /// <param name="side">["<c>borrow.side</c>"] Borrow or lend side</param>
        /// <param name="quantity">["<c>borrow.quantity</c>"] Quantity to borrow or lend</param>
        /// <param name="subAccountId">["<c>subaccountId</c>"] Subaccount ID</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendLiquidationPrice>> GetEstimatedLiquidationPriceAsync(
            string asset,
            BorrowLendSide side,
            decimal quantity,
            int? subAccountId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Borrow or lend an asset. Borrowing first redeems existing lends, and lending first repays existing borrows.
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/execute_borrow_lend" /><br />
        /// Endpoint:<br />
        /// POST /api/v1/borrowLend<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset name</param>
        /// <param name="side">["<c>side</c>"] Borrow or lend side</param>
        /// <param name="quantity">["<c>quantity</c>"] Quantity to borrow or lend</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> ExecuteBorrowLendAsync(string asset, BorrowLendSide side, decimal quantity, CancellationToken ct = default);

        /// <summary>
        /// Get borrow, repayment, lend and redemption history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/get_borrow_lend_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/borrowLend<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset name</param>
        /// <param name="positionId">["<c>positionId</c>"] Filter by position ID</param>
        /// <param name="type">["<c>type</c>"] Filter by event type</param>
        /// <param name="sources">["<c>sources</c>"] Filter by operation sources</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="startTime">["<c>from</c>"] Inclusive UTC start time</param>
        /// <param name="endTime">["<c>to</c>"] Exclusive UTC end time</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendMovement[]>> GetBorrowHistoryAsync(
            string? asset = null,
            string? positionId = null,
            BorrowLendEventType? type = null,
            IEnumerable<BorrowLendSource>? sources = null,
            SortDirection? sortDirection = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get interest payment history
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/get_interest_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/interest<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by trading symbol</param>
        /// <param name="positionId">["<c>positionId</c>"] Filter by position ID</param>
        /// <param name="asset">["<c>asset</c>"] Asset name</param>
        /// <param name="source">["<c>source</c>"] Filter by payment source</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackInterestPayment[]>> GetInterestHistoryAsync(
            string? symbol = null,
            string? positionId = null,
            string? asset = null,
            InterestPaymentSource? source = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get historical borrow and lend positions
        /// <para>
        /// Docs:<br />
        /// <a href="https://docs.backpack.exchange/#tag/Borrow-Lend/operation/get_borrow_lend_position_history" /><br />
        /// Endpoint:<br />
        /// GET /wapi/v1/history/borrowLend/positions<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>symbol</c>"] Asset name</param>
        /// <param name="side">["<c>side</c>"] Borrow or lend side</param>
        /// <param name="state">["<c>state</c>"] Filter by position state</param>
        /// <param name="sortDirection">["<c>sortDirection</c>"] Sort direction</param>
        /// <param name="limit">["<c>limit</c>"] Maximum number of records. Defaults to 100, maximum 1000</param>
        /// <param name="offset">["<c>offset</c>"] Number of records to skip. Defaults to 0</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BackpackBorrowLendPositionHistory[]>> GetBorrowPositionHistoryAsync(
            string? asset = null,
            BorrowLendSide? side = null,
            PositionState? state = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default);
    }
}
