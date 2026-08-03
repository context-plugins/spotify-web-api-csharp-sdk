using System;
using System.Text.Json.Serialization;

namespace SpotifyWebApi.Models;

public record PlayHistoryObject
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("track")]
    public TrackObject? Track { get; init; }

    /// <summary>
    /// The date and time the track was played.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("played_at")]
    public DateTimeOffset? PlayedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public ContextObject? Context { get; init; }
}
