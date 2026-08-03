using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record CursorObject
{
    /// <summary>
    /// The cursor to use as key to find the next page of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("after")]
    public string? After { get; init; }

    /// <summary>
    /// The cursor to use as key to find the previous page of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("before")]
    public string? Before { get; init; }
}
