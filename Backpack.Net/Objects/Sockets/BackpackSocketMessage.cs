using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Sockets;

internal record BackpackSocketMessage<T>
{
    [JsonPropertyName("stream")]
    public string Stream { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public T Data { get; set; } = default!;
}

internal class BackpackSocketRequest(string id, string method, string[] topics, string[]? signature)
{
    [JsonPropertyName("id")]
    public string Id { get; } = id;

    [JsonPropertyName("method")]
    public string Method { get; } = method;

    [JsonPropertyName("params")]
    public string[] Topics { get; } = topics;

    [JsonPropertyName("signature")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? Signature { get; } = signature;
}

internal record BackpackSocketResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("error")]
    public BackpackSocketError? Error { get; set; }
}

internal record BackpackSocketError
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
