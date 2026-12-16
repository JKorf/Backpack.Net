using System.Text.Json.Serialization;

namespace Backpack.Net.Objects.Models;

/// <summary>
/// Borrowing capacity for an asset
/// </summary>
public record BackpackMaxBorrowQuantity
{
    /// <summary>
    /// ["<c>symbol</c>"] Asset to borrow
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>maxBorrowQuantity</c>"] Maximum quantity that can be borrowed
    /// </summary>
    [JsonPropertyName("maxBorrowQuantity")]
    public decimal MaxBorrowQuantity { get; set; }
}
