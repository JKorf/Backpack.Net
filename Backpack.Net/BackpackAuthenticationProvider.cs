using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using System;
using System.Collections.Generic;
using CryptoExchange.Net;

#if NET8_0_OR_GREATER
using Backpack.Net.Objects.Options;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
#endif

namespace Backpack.Net
{
    internal class BackpackAuthenticationProvider : AuthenticationProvider<BackpackCredentials, BackpackCredentials>
    {
#if NET8_0_OR_GREATER
        private readonly Lazy<Ed25519Credential> _signingCredential;
#else
        internal const string _unsupportedMessage = "Backpack authenticated requests require .NET 8 or later for Ed25519 signing.";
#endif

        public BackpackAuthenticationProvider(BackpackCredentials credentials) : base(credentials, credentials)
        {
#if NET8_0_OR_GREATER
            _signingCredential = new Lazy<Ed25519Credential>(() => CreateSigningCredential(credentials));
#endif
        }

#if NET8_0_OR_GREATER
        private static Ed25519Credential CreateSigningCredential(BackpackCredentials credentials)
        {
            // RFC 8410 PKCS#8 PrivateKeyInfo for Ed25519 (OID 1.3.101.112), followed by the raw seed.
            ReadOnlySpan<byte> prefix = [0x30, 0x2e, 0x02, 0x01, 0x00, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x70, 0x04, 0x22, 0x04, 0x20];
            Span<byte> privateKey = stackalloc byte[prefix.Length + 32];
            prefix.CopyTo(privateKey);
            try
            {
                if (!Convert.TryFromBase64String(credentials.Secret, privateKey[prefix.Length..], out var written) || written != 32)
                    throw new ArgumentException("Expected a base64-encoded 32-byte Ed25519 seed.");

                var credential = new Ed25519Credential(credentials.Key, Convert.ToBase64String(privateKey));
                credential.GetSigningKey();
                return credential;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(privateKey);
            }
        }
#endif

        public override void ProcessRequest(RestApiClient apiClient, RestRequestConfiguration requestConfig)
        {
            if (!requestConfig.RequestDefinition.Authenticated)
                return;

#if NET8_0_OR_GREATER
            var definition = requestConfig.RequestDefinition;
            var instruction = (definition.Method.Method, definition.Path) switch
            {
                ("GET", "/api/v1/account") => "accountQuery",
                ("PATCH", "/api/v1/account") => "accountUpdate",
                ("GET", "/api/v1/account/limits/borrow") => "maxBorrowQuantity",
                ("GET", "/api/v1/account/limits/order") => "maxOrderQuantity",
                ("GET", "/api/v1/account/limits/withdrawal") => "maxWithdrawalQuantity",
                ("GET", "/api/v1/borrowLend/positions") => "borrowLendPositionQuery",
                ("POST", "/api/v1/borrowLend") => "borrowLendExecute",
                ("GET", "/wapi/v1/history/borrowLend") => "borrowHistoryQueryAll",
                ("GET", "/wapi/v1/history/interest") => "interestHistoryQueryAll",
                ("GET", "/wapi/v1/history/borrowLend/positions") => "borrowPositionHistoryQueryAll",
                ("POST", "/api/v1/account/convertDust") => "convertDust",
                ("GET", "/api/v1/capital") => "balanceQuery",
                ("GET", "/api/v1/capital/collateral") => "collateralQuery",
                ("GET", "/wapi/v1/capital/deposits") => "depositQueryAll",
                ("GET", "/wapi/v1/capital/deposit/address") => "depositAddressQuery",
                ("GET", "/wapi/v1/capital/withdrawals") => "withdrawalQueryAll",
                ("POST", "/wapi/v1/capital/withdrawals") => "withdraw",
                ("GET", "/wapi/v1/history/dust") => "dustHistoryQueryAll",
                ("GET", "/wapi/v1/history/settlement") => "settlementHistoryQueryAll",
                ("GET", "/api/v1/order") => "orderQuery",
                ("POST", "/api/v1/order") => "orderExecute",
                ("DELETE", "/api/v1/order") => "orderCancel",
                ("POST", "/api/v1/orders") => "orderExecute",
                ("GET", "/api/v1/orders") => "orderQueryAll",
                ("DELETE", "/api/v1/orders") => "orderCancelAll",
                ("GET", "/wapi/v1/history/fills") => "fillHistoryQueryAll",
                ("GET", "/wapi/v1/history/orders") => "orderHistoryQueryAll",
                ("GET", "/api/v1/position") => "positionQuery",
                ("GET", "/wapi/v1/history/funding") => "fundingHistoryQueryAll",
                ("GET", "/wapi/v1/history/position") => "positionHistoryQueryAll",
                _ => throw new NotSupportedException($"No signing instruction for {definition.Method} {definition.Path}")
            };

            var options = (BackpackRestOptions)apiClient.ClientOptions;
            var window = (options.ReceiveWindow.Ticks / TimeSpan.TicksPerMillisecond).ToString(CultureInfo.InvariantCulture);
            var timestamp = GetMillisecondTimestamp(apiClient, false);
            var payload = new StringBuilder();
            var parameters = requestConfig.GetPositionParameters();
            if (parameters.BodyValue is Parameters[] orders)
            {
                // Sign each order in submission order, then append the shared timestamp and window once.
                foreach (var order in orders)
                    AppendInstruction(payload, instruction, order);
            }
            else
            {
                AppendInstruction(payload, instruction, parameters);
            }
            payload.Append("&timestamp=").Append(timestamp).Append("&window=").Append(window);

            var bytes = Encoding.UTF8.GetBytes(payload.ToString());
            requestConfig.Headers ??= new Dictionary<string, string>();
            requestConfig.Headers["X-API-Key"] = ApiCredentials.Key;
            requestConfig.Headers["X-Timestamp"] = timestamp;
            requestConfig.Headers["X-Window"] = window;
            requestConfig.Headers["X-Signature"] = SignEd25519(_signingCredential.Value, bytes, SignOutputType.Base64);
            if (instruction == "orderExecute")
            {
                if (definition.Path == "/api/v1/order")
                {
                    if (LibraryHelpers.TryGetClientReference(() => options.BrokerKey, "Backpack", null, out var id))
                        requestConfig.Headers["X-BROKER-KEY"] = id!;
                }
            }
#else
            throw new PlatformNotSupportedException(_unsupportedMessage);
#endif
        }

#if NET8_0_OR_GREATER
        private static void AppendInstruction(StringBuilder payload, string instruction, Parameters parameters)
        {
            if (payload.Length != 0)
                payload.Append('&');
            payload.Append("instruction=").Append(instruction);
            foreach (var parameter in parameters.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                // Backpack excludes nested recipient information from the withdrawal signature.
                if (parameter.Key == "recipientInformation")
                    continue;

                if (parameter.Value is string[] values)
                {
                    foreach (var item in values)
                        payload.Append('&').Append(parameter.Key).Append('=').Append(item);
                    continue;
                }

                var value = parameter.Value is bool flag
                    ? (flag ? "true" : "false")
                    : Convert.ToString(parameter.Value, CultureInfo.InvariantCulture);
                payload.Append('&').Append(parameter.Key).Append('=').Append(value);
            }
        }
#endif

        internal string[] GetSubscriptionSignature(SocketApiClient client)
        {
#if NET8_0_OR_GREATER
            const string window = "5000";
            var timestamp = GetMillisecondTimestamp(client, false);
            var payload = $"instruction=subscribe&timestamp={timestamp}&window={window}";
            var signature = SignEd25519(_signingCredential.Value, Encoding.UTF8.GetBytes(payload), SignOutputType.Base64);
            return [ApiCredentials.Key, signature, timestamp, window];
#else
            throw new PlatformNotSupportedException(_unsupportedMessage);
#endif
        }

        public override Query? GetAuthenticationQuery(SocketApiClient apiClient, SocketConnection connection, Dictionary<string, object?>? context = null)
        {
            return null;
        }
    }
}
