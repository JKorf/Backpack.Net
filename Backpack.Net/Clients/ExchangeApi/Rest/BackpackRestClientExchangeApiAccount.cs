using CryptoExchange.Net.Objects;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class BackpackRestClientExchangeApiAccount : IBackpackRestClientExchangeApiAccount
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private static readonly HttpMethod _patchMethod = new HttpMethod("PATCH");
        private readonly BackpackRestClientExchangeApi _baseClient;

        internal BackpackRestClientExchangeApiAccount(BackpackRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Account

        /// <inheritdoc />
        public async Task<HttpResult<BackpackAccount>> GetAccountAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/account", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackAccount>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Update Account

        /// <inheritdoc />
        public async Task<HttpResult> UpdateAccountAsync(bool? autoBorrowSettlements = null, bool? autoLend = null, bool? autoRepayBorrows = null, decimal? leverageLimit = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("autoBorrowSettlements", autoBorrowSettlements);
            parameters.Add("autoLend", autoLend);
            parameters.Add("autoRepayBorrows", autoRepayBorrows);
            parameters.Add("leverageLimit", leverageLimit);
            var request = _definitions.GetOrCreate(_patchMethod, _baseClient.BaseAddress, "/api/v1/account", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Max Borrow Quantity

        /// <inheritdoc />
        public async Task<HttpResult<BackpackMaxBorrowQuantity>> GetMaxBorrowQuantityAsync(string asset, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/account/limits/borrow", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackMaxBorrowQuantity>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Max Order Quantity

        /// <inheritdoc />
        public async Task<HttpResult<BackpackMaxOrderQuantity>> GetMaxOrderQuantityAsync(string symbol, OrderSide side, decimal? price = null, bool? reduceOnly = null, bool? autoBorrow = null, bool? autoBorrowRepay = null, bool? autoLendRedeem = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("side", side);
            parameters.Add("price", price);
            parameters.Add("reduceOnly", reduceOnly);
            parameters.Add("autoBorrow", autoBorrow);
            parameters.Add("autoBorrowRepay", autoBorrowRepay);
            parameters.Add("autoLendRedeem", autoLendRedeem);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/account/limits/order", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackMaxOrderQuantity>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Max Withdrawal Quantity

        /// <inheritdoc />
        public async Task<HttpResult<BackpackMaxWithdrawalQuantity>> GetMaxWithdrawalQuantityAsync(string asset, bool? autoBorrow = null, bool? autoLendRedeem = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("autoBorrow", autoBorrow);
            parameters.Add("autoLendRedeem", autoLendRedeem);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/account/limits/withdrawal", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackMaxWithdrawalQuantity>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Convert Dust

        /// <inheritdoc />
        public async Task<HttpResult> ConvertDustAsync(string? asset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v1/account/convertDust", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Balances

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBalance[]>> GetBalancesAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/capital", BackpackExchange.RateLimiter.Backpack, 1, true);
            var result = await _baseClient.SendAsync<Dictionary<string, BackpackBalance>>(request, null, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<BackpackBalance[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x => x.Value with { Asset = x.Key }).ToArray());
        }

        #endregion

        #region Get Collateral

        /// <inheritdoc />
        public async Task<HttpResult<BackpackAccountCollateral>> GetCollateralAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/capital/collateral", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackAccountCollateral>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Deposits

        /// <inheritdoc />
        public async Task<HttpResult<BackpackDeposit[]>> GetDepositsAsync(string? transactionHash = null, bool? excludePlatform = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("transactionHash", transactionHash);
            parameters.Add("excludePlatform", excludePlatform);
            parameters.Add("from", startTime);
            parameters.Add("to", endTime);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/capital/deposits", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackDeposit[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Deposit Address

        /// <inheritdoc />
        public async Task<HttpResult<BackpackDepositAddress>> GetDepositAddressAsync(string network, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("blockchain", network);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/capital/deposit/address", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackDepositAddress>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Withdrawals

        /// <inheritdoc />
        public async Task<HttpResult<BackpackWithdrawal[]>> GetWithdrawalsAsync(int? id = null, string? clientId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("id", id);
            parameters.Add("clientId", clientId);
            parameters.Add("from", startTime);
            parameters.Add("to", endTime);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/capital/withdrawals", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackWithdrawal[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Withdraw

        /// <inheritdoc />
        public async Task<HttpResult<BackpackWithdrawal>> WithdrawAsync(string asset, decimal quantity, string address, string network, string? clientId = null, string? twoFactorToken = null, bool? autoBorrow = null, bool? autoLendRedeem = null, BackpackWithdrawalRecipientInformation? recipientInformation = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("quantity", quantity);
            parameters.Add("address", address);
            parameters.Add("blockchain", network);
            parameters.Add("clientId", clientId);
            parameters.Add("twoFactorToken", twoFactorToken);
            parameters.Add("autoBorrow", autoBorrow);
            parameters.Add("autoLendRedeem", autoLendRedeem);
            parameters.AddRaw("recipientInformation", recipientInformation);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/wapi/v1/capital/withdrawals", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackWithdrawal>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Dust Conversion History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackDustConversion[]>> GetDustConversionHistoryAsync(string? asset = null, long? id = null, SortDirection? sortDirection = null, int? limit = null, long? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("id", id);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/dust", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackDustConversion[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Settlement History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackSettlement[]>> GetSettlementHistoryAsync(SettlementSourceFilter? source = null, SortDirection? sortDirection = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? offset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("source", source);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("from", startTime);
            parameters.Add("to", endTime);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/settlement", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackSettlement[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Funding Payments

        /// <inheritdoc />
        public async Task<HttpResult<BackpackFundingPayment[]>> GetFundingPaymentsAsync(
            string? symbol = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/funding", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackFundingPayment[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Borrow Lend Positions

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendPosition[]>> GetBorrowLendPositionsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/borrowLend/positions", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackBorrowLendPosition[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Estimated Liquidation Price

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendLiquidationPrice>> GetEstimatedLiquidationPriceAsync(
            string asset,
            BorrowLendSide side,
            decimal quantity,
            int? subAccountId = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            // The session endpoint takes the execution payload as standard base64-encoded JSON.
            var borrow = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            borrow.Add("symbol", asset);
            borrow.Add("side", side);
            borrow.Add("quantity", quantity);
            var json = JsonSerializer.SerializeToUtf8Bytes(borrow, BackpackExchange._serializerContext.GetTypeInfo(typeof(Parameters)));
            parameters.Add("borrow", Convert.ToBase64String(json));
            parameters.Add("subaccountId", subAccountId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v1/borrowLend/position/liquidationPrice", BackpackExchange.RateLimiter.Backpack, 1, false,
                preventCaching: true, preventRequestCoalescing: true);
            return await _baseClient.SendAsync<BackpackBorrowLendLiquidationPrice>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Execute Borrow Lend

        /// <inheritdoc />
        public async Task<HttpResult> ExecuteBorrowLendAsync(string asset, BorrowLendSide side, decimal quantity, CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._bodyParameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("side", side);
            parameters.Add("quantity", quantity);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v1/borrowLend", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Borrow History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendMovement[]>> GetBorrowHistoryAsync(
            string? asset = null,
            string? positionId = null,
            BorrowLendEventType? type = null,
            IEnumerable<BorrowLendSource>? sources = null,
            SortDirection? sortDirection = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("positionId", positionId);
            parameters.Add("type", type);
            parameters.AddCommaSeparated("sources", sources);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("from", startTime);
            parameters.Add("to", endTime);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/borrowLend", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackBorrowLendMovement[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Interest History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackInterestPayment[]>> GetInterestHistoryAsync(
            string? symbol = null,
            string? positionId = null,
            string? asset = null,
            InterestPaymentSource? source = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("positionId", positionId);
            parameters.Add("asset", asset);
            parameters.Add("source", source);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/interest", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackInterestPayment[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Borrow Position History

        /// <inheritdoc />
        public async Task<HttpResult<BackpackBorrowLendPositionHistory[]>> GetBorrowPositionHistoryAsync(
            string? asset = null,
            BorrowLendSide? side = null,
            PositionState? state = null,
            SortDirection? sortDirection = null,
            int? limit = null,
            long? offset = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(BackpackExchange._parameterSerializationSettings);
            parameters.Add("symbol", asset);
            parameters.Add("side", side);
            parameters.Add("state", state);
            parameters.Add("sortDirection", sortDirection);
            parameters.Add("limit", limit);
            parameters.Add("offset", offset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/wapi/v1/history/borrowLend/positions", BackpackExchange.RateLimiter.Backpack, 1, true);
            return await _baseClient.SendAsync<BackpackBorrowLendPositionHistory[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
