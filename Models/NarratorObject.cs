using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record NarratorObject
{
    /// <summary>
    /// The name of the Narrator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
