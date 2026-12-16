using Backpack.Net.Enums;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get Deposit Addresses

        public GetDepositAddressesOptions GetDepositAddressesOptions { get; } = new GetDepositAddressesOptions(_exchangeName, true)
        {
            ParameterRuleOverrides = [RequestParameterRuleOverride<GetDepositAddressesRequest>.Required(x => x.Network)]
        };

        async Task<IExchangeCallResult<SharedDepositAddress[]>> IGetDepositAddresses.GetDepositAddressesAsync(GetDepositAddressesRequest request, CancellationToken ct)
            => await GetDepositAddressesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedDepositAddress[]>> GetDepositAddressesAsync(GetDepositAddressesRequest request, CancellationToken ct = default)
        {
            var error = GetDepositAddressesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedDepositAddress[]>(Exchange, error);

            if (string.IsNullOrWhiteSpace(request.Network))
                return HttpResult.Fail<SharedDepositAddress[]>(Exchange, ArgumentError.Invalid(nameof(request.Network), "Specify a network"));

            var result = await _api.Account.GetDepositAddressAsync(request.Network!, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedDepositAddress[]>(result);

            return HttpResult.Ok(result, new[] { new SharedDepositAddress(request.Asset, result.Data.Address) { Network = request.Network } });
        }

        #endregion

        #region Withdraw

        public WithdrawOptions WithdrawOptions { get; } = new WithdrawOptions(_exchangeName)
        {
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<WithdrawRequest>.Required(x => x.Network),
                RequestParameterRuleOverride<WithdrawRequest>.NotSupported(x => x.AddressTag)
            ]
        };

        async Task<IExchangeCallResult<SharedId>> IWithdraw.WithdrawAsync(WithdrawRequest request, CancellationToken ct)
            => await WithdrawAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> WithdrawAsync(WithdrawRequest request, CancellationToken ct = default)
        {
            var error = WithdrawOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedId>(Exchange, error);

            if (request.AddressTag != null || string.IsNullOrWhiteSpace(request.Network))
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(request), "Specify a network and an address without a tag"));

            var result = await _api.Account.WithdrawAsync(request.Asset, request.Quantity, request.Address, request.Network!, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedId>(result);

            return HttpResult.Ok(result, new SharedId(result.Data.Id.ToString(CultureInfo.InvariantCulture)));
        }

        #endregion

        #region Get Deposit History

        public GetDepositHistoryOptions GetDepositHistoryOptions { get; } = new GetDepositHistoryOptions(_exchangeName, false, true, true, 1000)
        {
            RequestNotes = "Asset filtering is applied to each page of account history."
        };

        async Task<IExchangeCallResult<SharedDeposit[]>> IGetDepositHistory.GetDepositHistoryAsync(GetDepositsRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetDepositHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedDeposit[]>> GetDepositHistoryAsync(GetDepositsRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetDepositHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetDepositHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedDeposit[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var result = await _api.Account.GetDepositsAsync(startTime: request.StartTime, endTime: request.EndTime,
                limit: limit, offset: nextPageToken?.Offset, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedDeposit[]>(result);

            var data = result.Data.Where(x => request.Asset == null || string.Equals(request.Asset, x.Asset, StringComparison.OrdinalIgnoreCase))
                .Select(x =>
                {
                    var status = x.Status switch
                    {
                        DepositStatus.Confirmed => SharedTransferStatus.Completed,
                        DepositStatus.Cancelled or DepositStatus.Declined or DepositStatus.Expired or DepositStatus.Refunded => SharedTransferStatus.Failed,
                        _ => SharedTransferStatus.InProgress
                    };
                    return new SharedDeposit(x.Asset, x.Quantity, status == SharedTransferStatus.Completed, x.CreateTime, status)
                    {
                        Id = x.Id.ToString(CultureInfo.InvariantCulture),
                        TransactionId = x.TransactionHash,
                        Network = x.Source,
                        Tag = x.PlatformMemo
                    };
                }).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion

        #region Get Withdrawal History

        public GetWithdrawalHistoryOptions GetWithdrawalHistoryOptions { get; } = new GetWithdrawalHistoryOptions(_exchangeName, false, true, true, 1000)
        {
            RequestNotes = "Asset filtering is applied to each page of account history."
        };

        async Task<IExchangeCallResult<SharedWithdrawal[]>> IGetWithdrawalHistory.GetWithdrawalHistoryAsync(GetWithdrawalsRequest request, PageRequest? nextPageToken, CancellationToken ct)
            => await GetWithdrawalHistoryAsync(request, nextPageToken, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedWithdrawal[]>> GetWithdrawalHistoryAsync(GetWithdrawalsRequest request, PageRequest? nextPageToken = null, CancellationToken ct = default)
        {
            var error = GetWithdrawalHistoryOptions.ValidateRequest(request, this)
                ?? ValidatePage(request.Limit, GetWithdrawalHistoryOptions.MaxLimit, nextPageToken);
            if (error != null)
                return HttpResult.Fail<SharedWithdrawal[]>(Exchange, error);

            var limit = request.Limit ?? 100;
            var result = await _api.Account.GetWithdrawalsAsync(startTime: request.StartTime, endTime: request.EndTime,
                limit: limit, offset: nextPageToken?.Offset, ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedWithdrawal[]>(result);

            var data = result.Data.Where(x => request.Asset == null || string.Equals(request.Asset, x.Asset, StringComparison.OrdinalIgnoreCase))
                .Select(x =>
                {
                    var status = x.Status switch
                    {
                        WithdrawalStatus.Confirmed => SharedTransferStatus.Completed,
                        WithdrawalStatus.Refunded => SharedTransferStatus.Failed,
                        _ => SharedTransferStatus.InProgress
                    };
                    return new SharedWithdrawal(x.Asset, x.ToAddress, x.Quantity, status == SharedTransferStatus.Completed, x.CreateTime, status)
                    {
                        Id = x.Id.ToString(CultureInfo.InvariantCulture),
                        TransactionId = x.TransactionHash,
                        Network = x.Network,
                        Fee = x.Fee
                    };
                }).ToArray();
            return HttpResult.Ok(result, data, NextOffset(nextPageToken, result.Data.Length, limit));
        }

        #endregion
    }
}
