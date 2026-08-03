using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// Indicates the modality (major or minor) of a section, the type of scale from which its melodic content is derived. This field will contain a 0 for "minor", a 1 for "major", or a -1 for no result. Note that the major key (e.g. C major) could more likely be confused with the minor key at 3 semitones lower (e.g. A minor) as both keys carry the same pitches.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<Mode>))]
public sealed record Mode : IntEnum<Mode>
{
    private Mode(int value) : base(value)
    {
    }

    public static readonly Mode Negative1 = new(-1);

    public static readonly Mode Value0 = new(0);

    public static readonly Mode Value1 = new(1);

    public static Mode FromValue(int value) => FromValueCore(value);
}
