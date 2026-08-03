using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// The ID type: either <c>artist</c> or <c>user</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ItemType3>))]
public sealed record ItemType3 : StringEnum<ItemType3>
{
    private ItemType3(string value) : base(value)
    {
    }

    public static readonly ItemType3 Artist = new("artist");

    public static readonly ItemType3 User = new("user");

    public static ItemType3 FromValue(string value) => FromValueCore(value);
}
