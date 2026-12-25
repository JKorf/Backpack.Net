using CryptoExchange.Net.Objects;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Backpack.Net.Interfaces.Clients.ExchangeApi;
using Backpack.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using Backpack.Net.Clients.MessageHandlers;
using System.Collections.Generic;

namespace Backpack.Net.Clients.ExchangeApi
{
    /// <inheritdoc cref="IBackpackRestClientExchangeApi" />
    internal partial class BackpackRestClientExchangeApi : RestApiClient<BackpackEnvironment, BackpackAuthenticationProvider, BackpackCredentials>, IBackpackRestClientExchangeApi
    {
        #region fields 
        private readonly Lazy<BackpackRestClientExchangeSharedApi> _sharedApi;

        protected override ErrorMapping ErrorMapping => BackpackErrors.Errors;

        internal new BackpackRestOptions ClientOptions => (BackpackRestOptions)base.ClientOptions;

        /// <inheritdoc />
        protected override IRestMessageHandler MessageHandler { get; } = new BackpackRestMessageHandler(BackpackErrors.Errors);
        #endregion

        #region Api clients
        /// <inheritdoc />
        public IBackpackRestClientExchangeApiAccount Account { get; }
        /// <inheritdoc />
        public IBackpackRestClientExchangeApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public IBackpackRestClientExchangeApiTrading Trading { get; }
        /// <inheritdoc />
        public string ExchangeName => "Backpack";
        #endregion

        #region constructor/destructor
        internal BackpackRestClientExchangeApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, BackpackRestOptions options)
            : base(loggerFactory, BackpackExchange.Metadata.Id, httpClient, options.Environment.RestClientAddress, options, options.ExchangeOptions)
        {
            Account = new BackpackRestClientExchangeApiAccount(this);
            ExchangeData = new BackpackRestClientExchangeApiExchangeData(_logger, this);
            Trading = new BackpackRestClientExchangeApiTrading(_logger, this);

            _sharedApi = new(() => new BackpackRestClientExchangeSharedApi(this));
        }
        #endregion


        /// <inheritdoc />
        public IBackpackRestClientExchangeSharedApi SharedApi => _sharedApi.Value;

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BackpackExchange._serializerContext);


        /// <inheritdoc />
        protected override BackpackAuthenticationProvider CreateAuthenticationProvider(BackpackCredentials credentials)
            => new BackpackAuthenticationProvider(credentials);

        internal async Task<HttpResult> SendAsync(RequestDefinition definition, Parameters? parameters, CancellationToken cancellationToken, int? weight = null)
        {
            var result = await SendAsync<Unit>(definition, parameters, cancellationToken, weight).ConfigureAwait(false);
            return result;
        }

        internal async Task<HttpResult<T>> SendAsync<T>(
            RequestDefinition definition,
            Parameters? parameters,
            CancellationToken cancellationToken, 
            int? weight = null,
            Dictionary<string, string>? headers = null)
        {
#if !NET8_0_OR_GREATER
            // Check before the base client starts time synchronization or wraps signing exceptions.
            if (definition.Authenticated)
                throw new PlatformNotSupportedException(BackpackAuthenticationProvider._unsupportedMessage);
#endif
            var result = await base.SendAsync<T>(definition, parameters, cancellationToken, headers, weight).ConfigureAwait(false);
            if (!result.Success)
                return result;

            if (!definition.AllowEmptyResponse && result.Data == null)
                return HttpResult.Fail<T>(result, new ServerError(ErrorType.Unknown, "No data for symbol"));

            return result;
        }

        /// <inheritdoc />
        protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
            => ExchangeData.GetServerTimeAsync();

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null) 
            => BackpackExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    }
}
