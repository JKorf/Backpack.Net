using Backpack.Net.Enums;
using Backpack.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get All Assets

        public GetAllAssetsOptions GetAllAssetsOptions { get; } = new GetAllAssetsOptions(_exchangeName, false);

        async Task<IExchangeCallResult<SharedAsset[]>> IGetAllAssets.GetAllAssetsAsync(GetAssetsRequest request, CancellationToken ct)
            => await GetAllAssetsAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedAsset[]>> GetAllAssetsAsync(GetAssetsRequest request, CancellationToken ct = default)
        {
            var error = GetAllAssetsOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedAsset[]>(Exchange, error);

            var result = await _api.ExchangeData.GetAssetsAsync(ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedAsset[]>(result);

            return HttpResult.Ok(result, result.Data.Select(MapAsset).ToArray());
        }

        #endregion

        #region Get Balances

        public GetBalancesOptions GetBalancesOptions { get; } = new GetBalancesOptions(_exchangeName, AccountTypeFilter.Spot, AccountTypeFilter.Futures)
        {
            RequestNotes = "Spot and perpetual trading share the same balances."
        };

        async Task<IExchangeCallResult<SharedBalance[]>> IGetBalances.GetBalancesAsync(GetBalancesRequest request, CancellationToken ct)
            => await GetBalancesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedBalance[]>> GetBalancesAsync(GetBalancesRequest request, CancellationToken ct = default)
        {
            var error = GetBalancesOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedBalance[]>(Exchange, error);

            var result = await _api.Account.GetBalancesAsync(ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedBalance[]>(result);

            return HttpResult.Ok(result, result.Data.Select(x =>
                new SharedBalance(SupportedTradingModes, x.Asset, x.Available, x.Available + x.Locked + x.Staked)).ToArray());
        }

        #endregion

        #region Get Fees

        public GetFeeOptions GetFeeOptions { get; } = new GetFeeOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedFee>> IGetFees.GetFeesAsync(GetFeeRequest request, CancellationToken ct)
            => await GetFeesAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFee>> GetFeesAsync(GetFeeRequest request, CancellationToken ct = default)
        {
            var error = GetFeeOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedFee>(Exchange, error);

            var result = await _api.Account.GetAccountAsync(ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedFee>(result);

            // Backpack returns basis points. Shared fees are percentages.
            var fees = request.Symbol!.TradingMode == TradingMode.Spot
                ? new SharedFee(result.Data.SpotMakerFee / 100, result.Data.SpotTakerFee / 100)
                : new SharedFee(result.Data.FuturesMakerFee / 100, result.Data.FuturesTakerFee / 100);
            return HttpResult.Ok(result, fees);
        }

        #endregion

        private static SharedAsset MapAsset(BackpackAsset asset)
            => new SharedAsset(asset.Asset)
            {
                FullName = asset.DisplayName,
                Networks = asset.Tokens.Select(x => new SharedAssetNetwork(x.Network)
                {
                    FullName = x.DisplayName,
                    DepositEnabled = x.DepositEnabled,
                    WithdrawEnabled = x.WithdrawalEnabled,
                    MinWithdrawQuantity = x.MinimumWithdrawal,
                    MaxWithdrawQuantity = x.MaximumWithdrawal,
                    WithdrawFee = x.WithdrawalFee,
                    ContractAddress = x.ContractAddress
                }).ToArray()
            };
    }
}
