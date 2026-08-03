using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record TooManyRequests1Error
{
    [JsonPropertyName("error")]
    public required ErrorObject Error { get; init; }
}
