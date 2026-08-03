using SpotifyWebApi.Core.Authentication.OAuth2;
using SpotifyWebApi.Core.Authentication.OAuth2.AuthorizationCode;
using SpotifyWebApi.Core.Configuration;
using SpotifyWebApi.Servers;

namespace SpotifyWebApi;

public class SpotifyWebApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    /// <summary>
    /// Spotify supports OAuth 2.0 for authenticating all API requests.
    /// </summary>
    public OAuth2AuthorizationCodeCredentials? Oauth20 { get; set; }
    public IOAuth2RefreshableTokenStrategy<OAuth2AuthorizationCodeCredentials>? Oauth20TokenStrategy { get; set; }
}
