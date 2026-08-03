using System.Text.Json.Serialization;
using SpotifyWebApi.Core.Enum;

namespace SpotifyWebApi.Models.Enums;

/// <summary>
/// The precision with which <c>release_date</c> value is known.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReleaseDatePrecision>))]
public sealed record ReleaseDatePrecision : StringEnum<ReleaseDatePrecision>
{
    private ReleaseDatePrecision(string value) : base(value)
    {
    }

    public static readonly ReleaseDatePrecision Year = new("year");

    public static readonly ReleaseDatePrecision Month = new("month");

    public static readonly ReleaseDatePrecision Day = new("day");

    public static ReleaseDatePrecision FromValue(string value) => FromValueCore(value);
}
