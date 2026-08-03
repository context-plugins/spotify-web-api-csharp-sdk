using System.Text.Json.Serialization;
using SpotifyWebApi.Models.Enums;

namespace SpotifyWebApi.Models;

public record AlbumRestrictionObject
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public Reason? Reason { get; init; }
}
