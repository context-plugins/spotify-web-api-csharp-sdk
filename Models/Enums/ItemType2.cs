using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// The ID type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ItemType2>))]
public sealed record ItemType2 : StringEnum<ItemType2>
{
    private ItemType2(string value) : base(value)
    {
    }

    public static readonly ItemType2 Artist = new("artist");

    public static readonly ItemType2 User = new("user");

    public static ItemType2 FromValue(string value) => FromValueCore(value);
}
