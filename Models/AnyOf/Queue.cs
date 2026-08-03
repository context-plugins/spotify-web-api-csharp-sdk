using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Extensions;
using SpotifyWebApi.Core.Models;

namespace SpotifyWebApi.Models.AnyOf;

[JsonConverter(typeof(QueueConverter))]
public record Queue
{
    private readonly Optional<TrackObject> _trackObjectValue;

    private readonly Optional<EpisodeObject> _episodeObjectValue;

    private Queue(Optional<TrackObject> trackObjectValue, Optional<EpisodeObject> episodeObjectValue)
    {
        _trackObjectValue = trackObjectValue;
        _episodeObjectValue = episodeObjectValue;
    }

    public static Queue TrackObject(TrackObject value) => new(Optional<TrackObject>.Some(value), default);

    public static Queue EpisodeObject(EpisodeObject value) =>
        new(default, Optional<EpisodeObject>.Some(value));

    public bool TryGetTrackObject(out TrackObject value) => _trackObjectValue.TryGetValue(out value);

    public bool TryGetEpisodeObject(out EpisodeObject value) => _episodeObjectValue.TryGetValue(out value);

    public static implicit operator Queue(TrackObject value) => TrackObject(value);

    public static implicit operator Queue(EpisodeObject value) => EpisodeObject(value);
}

file sealed class QueueConverter : JsonConverter<Queue>
{
    public override Queue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TrackObject>(root, options, out var trackObjectValue))
        {
            return Queue.TrackObject(trackObjectValue);
        }
        if (JsonSerializer.TryDeserialize<EpisodeObject>(root, options, out var episodeObjectValue))
        {
            return Queue.EpisodeObject(episodeObjectValue);
        }
        throw new JsonException($"JSON does not match TrackObject or EpisodeObject schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Queue value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Queue)} contains no valid value to serialize.");
        }
    }
}
