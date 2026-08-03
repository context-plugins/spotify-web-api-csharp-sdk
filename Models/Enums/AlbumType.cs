using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// The type of the album.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlbumType>))]
public sealed record AlbumType : StringEnum<AlbumType>
{
    private AlbumType(string value) : base(value)
    {
    }

    public static readonly AlbumType Album = new("album");

    public static readonly AlbumType Single = new("single");

    public static readonly AlbumType Compilation = new("compilation");

    public static AlbumType FromValue(string value) => FromValueCore(value);
}
