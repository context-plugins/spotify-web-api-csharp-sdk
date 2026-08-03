using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record Unauthorized1Error
{
    [JsonPropertyName("error")]
    public required ErrorObject Error { get; init; }
}
