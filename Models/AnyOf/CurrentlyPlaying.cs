using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Extensions;
using SpotifyWebApi.Core.Models;

namespace SpotifyWebApi.Models.AnyOf;

/// <summary>
/// The currently playing track or episode. Can be <c>null</c>.
/// </summary>
[JsonConverter(typeof(CurrentlyPlayingConverter))]
public record CurrentlyPlaying
{
    private readonly Optional<TrackObject> _trackObjectValue;

    private readonly Optional<EpisodeObject> _episodeObjectValue;

    private CurrentlyPlaying(Optional<TrackObject> trackObjectValue, Optional<EpisodeObject> episodeObjectValue)
    {
        _trackObjectValue = trackObjectValue;
        _episodeObjectValue = episodeObjectValue;
    }

    public static CurrentlyPlaying TrackObject(TrackObject value) =>
        new(Optional<TrackObject>.Some(value), default);

    public static CurrentlyPlaying EpisodeObject(EpisodeObject value) =>
        new(default, Optional<EpisodeObject>.Some(value));

    public bool TryGetTrackObject(out TrackObject value) => _trackObjectValue.TryGetValue(out value);

    public bool TryGetEpisodeObject(out EpisodeObject value) => _episodeObjectValue.TryGetValue(out value);

    public static implicit operator CurrentlyPlaying(TrackObject value) => TrackObject(value);

    public static implicit operator CurrentlyPlaying(EpisodeObject value) => EpisodeObject(value);
}

file sealed class CurrentlyPlayingConverter : JsonConverter<CurrentlyPlaying>
{
    public override CurrentlyPlaying Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TrackObject>(root, options, out var trackObjectValue))
        {
            return CurrentlyPlaying.TrackObject(trackObjectValue);
        }
        if (JsonSerializer.TryDeserialize<EpisodeObject>(root, options, out var episodeObjectValue))
        {
            return CurrentlyPlaying.EpisodeObject(episodeObjectValue);
        }
        throw new JsonException($"JSON does not match TrackObject or EpisodeObject schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, CurrentlyPlaying value, JsonSerializerOptions options)
    {
        if (value.TryGetTrackObject(out var trackObjectValue))
        {
            JsonSerializer.Serialize(writer, trackObjectValue, options);
        }
        else if (value.TryGetEpisodeObject(out var episodeObjectValue))
        {
            JsonSerializer.Serialize(writer, episodeObjectValue, options);
        }
        else
        {
            throw new JsonException($"{nameof(CurrentlyPlaying)} contains no valid value to serialize.");
        }
    }
}
