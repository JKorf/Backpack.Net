using Backpack.Net.Objects.Models;
using System;
using System.Text.Json.Serialization;

namespace Backpack.Net.Converters
{

    [JsonSerializable(typeof(BackpackSymbol))]
    [JsonSerializable(typeof(BackpackSymbol[]))]
    [JsonSerializable(typeof(BackpackOrderBook))]
    [JsonSerializable(typeof(BackpackKline[]))]
    [JsonSerializable(typeof(BackpackTicker))]
    [JsonSerializable(typeof(BackpackTicker[]))]
    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(int?))]
    [JsonSerializable(typeof(int))]
    [JsonSerializable(typeof(long?))]
    [JsonSerializable(typeof(long))]
    [JsonSerializable(typeof(decimal))]
    [JsonSerializable(typeof(decimal?))]
    [JsonSerializable(typeof(DateTime))]
    [JsonSerializable(typeof(DateTime?))]
    internal partial class BackpackSourceGenerationContext : JsonSerializerContext
    {
    }
}
