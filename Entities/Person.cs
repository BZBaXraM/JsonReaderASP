using System.Text.Json.Serialization;

namespace Entities;

public class Person
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("age")] public int Age { get; set; }
    [JsonPropertyName("city")] public string City { get; set; } = string.Empty;
    [JsonPropertyName("isMarried")] public bool IsMarried { get; set; }
    [JsonPropertyName("hobbies")] public string[] Hobbies { get; set; } = [];
    [JsonPropertyName("address")] public Address Address { get; set; } = null!;
}