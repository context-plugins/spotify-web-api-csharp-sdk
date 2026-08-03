using Microsoft.Extensions.Logging;

namespace SpotifyWebApi.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
