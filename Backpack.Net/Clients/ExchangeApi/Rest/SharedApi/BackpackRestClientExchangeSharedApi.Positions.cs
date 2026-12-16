using Backpack.Net.Enums;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backpack.Net.Clients.ExchangeApi
{
    internal partial class BackpackRestClientExchangeSharedApi
    {
        #region Get Positions

        public GetPositionsOptions GetPositionsOptions { get; } = new GetPositionsOptions(_exchangeName, true);

        async Task<IExchangeCallResult<SharedPosition[]>> IGetPositions.GetPositionsAsync(GetPositionsRequest request, CancellationToken ct)
            => await GetPositionsAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedPosition[]>> GetPositionsAsync(GetPositionsRequest request, CancellationToken ct = default)
        {
            var error = GetPositionsOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedPosition[]>(Exchange, error);

            var result = await _api.Trading.GetOpenPositionsAsync(SymbolType.Perpetual, request.Symbol?.GetSymbol(FormatSymbol), ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedPosition[]>(result);

            return HttpResult.Ok(result, result.Data.Where(x => x.NetQuantity != 0).Select(x =>
                new SharedPosition(request.Symbol ?? ParseSymbol(x.Symbol), x.Symbol, new SharedOrderQuantity(Math.Abs(x.NetQuantity)), null)
                {
                    Id = x.PositionId,
                    PositionSide = x.NetQuantity > 0 ? SharedPositionSide.Long : SharedPositionSide.Short,
                    PositionMode = SharedPositionMode.OneWay,
                    AverageOpenPrice = x.EntryPrice,
                    UnrealizedPnl = x.UnrealizedPnl,
                    LiquidationPrice = x.EstimatedLiquidationPrice
                }).ToArray());
        }

        #endregion

        #region Get Leverage

        public GetLeverageOptions GetLeverageOptions { get; } = new GetLeverageOptions(_exchangeName, true)
        {
            RequestNotes = "Returns the leverage limit for the entire account.",
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<GetLeverageRequest>.NotSupported(x => x.PositionSide),
                RequestParameterRuleOverride<GetLeverageRequest>.NotSupported(x => x.MarginMode)
            ]
        };

        async Task<IExchangeCallResult<SharedLeverage>> IGetLeverage.GetLeverageAsync(GetLeverageRequest request, CancellationToken ct)
            => await GetLeverageAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedLeverage>> GetLeverageAsync(GetLeverageRequest request, CancellationToken ct = default)
        {
            var error = GetLeverageOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, error);

            if (request.PositionSide != null || request.MarginMode != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, ArgumentError.Invalid(nameof(request), "Backpack returns leverage at account level"));

            var result = await _api.Account.GetAccountAsync(ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedLeverage(result.Data.LeverageLimit)) : HttpResult.Fail<SharedLeverage>(result);
        }

        #endregion

        #region Set Leverage

        public SetLeverageOptions SetLeverageOptions { get; } = new SetLeverageOptions(_exchangeName)
        {
            RequestNotes = "Changes the leverage limit for the entire account.",
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<SetLeverageRequest>.NotSupported(x => x.Side),
                RequestParameterRuleOverride<SetLeverageRequest>.NotSupported(x => x.MarginMode)
            ]
        };

        async Task<IExchangeCallResult<SharedLeverage>> ISetLeverage.SetLeverageAsync(SetLeverageRequest request, CancellationToken ct)
            => await SetLeverageAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedLeverage>> SetLeverageAsync(SetLeverageRequest request, CancellationToken ct = default)
        {
            var error = SetLeverageOptions.ValidateRequest(request, this);
            if (error != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, error);

            if (request.Side != null || request.MarginMode != null)
                return HttpResult.Fail<SharedLeverage>(Exchange, ArgumentError.Invalid(nameof(request), "Backpack sets leverage at account level"));

            var result = await _api.Account.UpdateAccountAsync(leverageLimit: request.Leverage, ct: ct).ConfigureAwait(false);
            return result.Success ? HttpResult.Ok(result, new SharedLeverage(request.Leverage)) : HttpResult.Fail<SharedLeverage>(result);
        }

        #endregion

        public SharedLeverageSettingMode LeverageSettingType => SharedLeverageSettingMode.PerAccount;
    }
}
