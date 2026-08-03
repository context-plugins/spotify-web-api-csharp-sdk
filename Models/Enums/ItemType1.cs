using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// The ID type: currently only <c>artist</c> is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ItemType1>))]
public sealed record ItemType1 : StringEnum<ItemType1>
{
    private ItemType1(string value) : base(value)
    {
    }

    public static readonly ItemType1 Artist = new("artist");

    public static ItemType1 FromValue(string value) => FromValueCore(value);
}
