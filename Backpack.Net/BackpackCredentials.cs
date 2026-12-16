using CryptoExchange.Net.Authentication;
using System;

namespace Backpack.Net
{
    /// <summary>
    /// Backpack API credentials
    /// </summary>
    public class BackpackCredentials : HMACCredential
    {
        /// <summary>
        /// Create new credentials
        /// </summary>
        public BackpackCredentials() { }

        /// <summary>
        /// Create credentials for Ed25519 request signing
        /// </summary>
        /// <param name="key">Base64-encoded Ed25519 public key</param>
        /// <param name="secret">Base64-encoded 32-byte Ed25519 private seed</param>
        public BackpackCredentials(string key, string secret) : base(key, secret)
        {
        }

        /// <summary>
        /// Copy the public key and Ed25519 seed from a key and secret pair
        /// </summary>
        /// <param name="credential">Key and secret pair</param>
        public BackpackCredentials(HMACCredential credential) : base(credential.Key, credential.Secret)
        {
        }

        /// <summary>
        /// Set the public key and private seed for Ed25519 signing
        /// </summary>
        /// <param name="key">Base64-encoded Ed25519 public key</param>
        /// <param name="secret">Base64-encoded 32-byte Ed25519 private seed</param>
        public BackpackCredentials WithHMAC(string key, string secret)
            => WithEd25519(key, secret);

        /// <summary>
        /// Set the public key and private seed for Ed25519 signing
        /// </summary>
        /// <param name="key">Base64-encoded Ed25519 public key</param>
        /// <param name="secret">Base64-encoded 32-byte Ed25519 private seed</param>
        public BackpackCredentials WithEd25519(string key, string secret)
        {
            if (!string.IsNullOrEmpty(Key)) throw new InvalidOperationException("Credentials already set");

            Key = key;
            Secret = secret;
            return this;
        }

        /// <inheritdoc />
        public override ApiCredentials Copy() => new BackpackCredentials(this);
    }
}
