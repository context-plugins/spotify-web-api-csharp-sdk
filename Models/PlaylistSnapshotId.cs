using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record PlaylistSnapshotId
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_id")]
    public string? SnapshotId { get; init; }
}
