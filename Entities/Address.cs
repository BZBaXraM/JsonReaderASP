using System.Text.Json.Serialization;

namespace Entities;

public class Address
{
    [JsonPropertyName("street")] public string Street { get; set; } = string.Empty;
    [JsonPropertyName("city")] public string City { get; set; } = string.Empty;
    [JsonPropertyName("state")] public string State { get; set; } = string.Empty;
}