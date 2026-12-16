using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

// Batch responses contain either order fields or an error alongside the operation discriminator.
internal record BackpackBatchOrderResult : BackpackOrder
{
    /// <summary>
    /// ["<c>operation</c>"] Outcome for this batch entry
    /// </summary>
    [JsonPropertyName("operation")]
    public BatchOrderOperation Operation { get; set; }
    /// <summary>
    /// ["<c>code</c>"] Exchange error code for a rejected order
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }
    /// <summary>
    /// ["<c>message</c>"] Reason for rejection
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}

[JsonConverter(typeof(EnumConverter<BatchOrderOperation>))]
internal enum BatchOrderOperation
{
    /// <summary>
    /// ["<c>Err</c>"] Rejected order
    /// </summary>
    [Map("Err")]
    Error,
    /// <summary>
    /// ["<c>Ok</c>"] Accepted order
    /// </summary>
    [Map("Ok")]
    Success
}
