using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record Track1
{
    /// <summary>
    /// Spotify URI
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uri")]
    public string? Uri { get; init; }
}
