using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// This field describes the relationship between the artist and the album.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlbumGroup>))]
public sealed record AlbumGroup : StringEnum<AlbumGroup>
{
    private AlbumGroup(string value) : base(value)
    {
    }

    public static readonly AlbumGroup Album = new("album");

    public static readonly AlbumGroup Single = new("single");

    public static readonly AlbumGroup Compilation = new("compilation");

    public static readonly AlbumGroup AppearsOn = new("appears_on");

    public static AlbumGroup FromValue(string value) => FromValueCore(value);
}
