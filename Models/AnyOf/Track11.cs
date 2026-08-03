using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Extensions;
using SpotifyWebApi.Core.Models;

namespace SpotifyWebApi.Models.AnyOf;

/// <summary>
/// Information about the track or episode.
/// </summary>
[JsonConverter(typeof(Track11Converter))]
public record Track11
{
    private readonly Optional<TrackObject> _trackObjectValue;

    private readonly Optional<EpisodeObject> _episodeObjectValue;

    private Track11(Optional<TrackObject> trackObjectValue, Optional<EpisodeObject> episodeObjectValue)
    {
        _trackObjectValue = trackObjectValue;
        _episodeObjectValue = episodeObjectValue;
    }

    public static Track11 TrackObject(TrackObject value) => new(Optional<TrackObject>.Some(value), default);

    public static Track11 EpisodeObject(EpisodeObject value) =>
        new(default, Optional<EpisodeObject>.Some(value));

    public bool TryGetTrackObject(out TrackObject value) => _trackObjectValue.TryGetValue(out value);

    public bool TryGetEpisodeObject(out EpisodeObject value) => _episodeObjectValue.TryGetValue(out value);

    public static implicit operator Track11(TrackObject value) => TrackObject(value);

    public static implicit operator Track11(EpisodeObject value) => EpisodeObject(value);
}

file sealed class Track11Converter : JsonConverter<Track11>
{
    public override Track11 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TrackObject>(root, options, out var trackObjectValue))
        {
            return Track11.TrackObject(trackObjectValue);
        }
        if (JsonSerializer.TryDeserialize<EpisodeObject>(root, options, out var episodeObjectValue))
        {
            return Track11.EpisodeObject(episodeObjectValue);
        }
        throw new JsonException($"JSON does not match TrackObject or EpisodeObject schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Track11 value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Track11)} contains no valid value to serialize.");
        }
    }
}
