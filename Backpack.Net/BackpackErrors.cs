using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Threading;

namespace Backpack.Net
{
    internal static class BackpackErrors
    {
        public static ErrorMapping Errors { get; } = new ErrorMapping(
            [
            new ErrorInfo(ErrorType.SystemError, true, "System maintenance", "MAINTENANCE"),
            new ErrorInfo(ErrorType.SystemError, false, "System error", "SERVER_ERROR"),

            new ErrorInfo(ErrorType.Timeout, false, "System timeout", "TIMEOUT"),

            new ErrorInfo(ErrorType.Unauthorized, false, "Unauthorized", "UNAUTHORIZED"),
            new ErrorInfo(ErrorType.Unauthorized, false, "Permission denied", "4013"),

            new ErrorInfo(ErrorType.InsufficientBalance, false, "Insufficient balance", "INSUFFICIENT_FUNDS"),
            new ErrorInfo(ErrorType.InsufficientBalance, false, "Insufficient margin", "INSUFFICIENT_MARGIN"),

            new ErrorInfo(ErrorType.RateLimitRequest, false, "Request rate limit", "TOO_MANY_REQUESTS"),
            new ErrorInfo(ErrorType.RateLimitOrder, false, "Order limit", "ORDER_LIMIT"),
            new ErrorInfo(ErrorType.MaxPosition, false, "Position limit", "POSITION_LIMIT"),

            new ErrorInfo(ErrorType.UnknownAsset, false, "Invalid asset", "INVALID_ASSET"),
            new ErrorInfo(ErrorType.UnknownSymbol, false, "Invalid symbol", "INVALID_MARKET", "INVALID_SYMBOL"),
            new ErrorInfo(ErrorType.UnknownOrder, false, "Invalid order", "INVALID_ORDER"),

            new ErrorInfo(ErrorType.InvalidParameter, false, "Invalid parameter", "INVALID_CLIENT_REQUEST"),
            new ErrorInfo(ErrorType.InvalidPrice, false, "Invalid price", "INVALID_PRICE"),
            new ErrorInfo(ErrorType.InvalidQuantity, false, "Invalid quantity", "INVALID_QUANTITY"),
            new ErrorInfo(ErrorType.NoPosition, false, "Invalid position", "INVALID_POSITION_ID")
            ]
            );
    }
}
