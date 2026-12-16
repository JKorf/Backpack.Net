namespace Backpack.Net.Objects
{
    /// <summary>
    /// Api addresses
    /// </summary>
    public class BackpackApiAddresses
    {
        /// <summary>
        /// The address used by the BackpackRestClient for the API
        /// </summary>
        public string RestClientAddress { get; set; } = "";
        /// <summary>
        /// The address used by the BackpackSocketClient for the websocket API
        /// </summary>
        public string SocketClientAddress { get; set; } = "";

        /// <summary>
        /// The default addresses to connect to the Backpack API
        /// </summary>
        public static BackpackApiAddresses Default = new BackpackApiAddresses
        {
            RestClientAddress = "https://api.backpack.exchange",
            SocketClientAddress = "wss://ws.backpack.exchange"
        };
    }
}
