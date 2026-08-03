using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Itemtype>))]
public sealed record Itemtype : StringEnum<Itemtype>
{
    private Itemtype(string value) : base(value)
    {
    }

    public static readonly Itemtype Album = new("album");

    public static readonly Itemtype Artist = new("artist");

    public static readonly Itemtype Playlist = new("playlist");

    public static readonly Itemtype Track = new("track");

    public static readonly Itemtype Show = new("show");

    public static readonly Itemtype Episode = new("episode");

    public static readonly Itemtype Audiobook = new("audiobook");

    public static Itemtype FromValue(string value) => FromValueCore(value);
}
