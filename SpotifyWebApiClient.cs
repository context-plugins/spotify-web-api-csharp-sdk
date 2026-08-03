using System.Net.Http;
using SpotifyWebApi.Api;
using SpotifyWebApi.Core;
using SpotifyWebApi.Core.Logging;
using SpotifyWebApi.Core.Models;

namespace SpotifyWebApi;

/// <summary>
/// You can use Spotify's Web API to discover music and podcasts, manage your Spotify library, control audio playback, and much more. Browse our available Web API endpoints using the sidebar at left, or via the navigation bar on top of this page on smaller screens.
/// <para>
/// In order to make successful Web API requests your app will need a valid access token. One can be obtained through &lt;a href="https://developer.spotify.com/documentation/general/guides/authorization-guide/"&gt;OAuth 2.0&lt;/a&gt;.
/// </para>
/// <para>
/// The base URI for all Web API requests is <c>https://api.spotify.com/v1</c>.
/// </para>
/// <para>
/// Need help? See our &lt;a href="https://developer.spotify.com/documentation/web-api/"&gt;Web API&lt;/a&gt; for more information, or visit the &lt;a href="https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer"&gt;Spotify for Developers community forum&lt;/a&gt; to ask questions and connect with other developers.
/// </para>
/// </summary>
public sealed class SpotifyWebApiClient
{
    public SpotifyWebApiClient(HttpClient httpClient, SpotifyWebApiClientOptions options)
    {
        var server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "SpotifyWebApiClient/2024.3.3 CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "2024.3.3"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "SpotifyWebApiClient");
        var rawClient =
            new RawClient(httpClient, urlFactory, httpStatusPolicy, headersFactory, resiliencePipelineFactory, httpLogger);
        var auth = new AuthSchemes(options, server, rawClient, urlFactory);
        Albums = new Albums(rawClient, server, auth);
        Artists = new Artists(rawClient, server, auth);
        Audiobooks = new Audiobooks(rawClient, server, auth);
        CategoriesApi = new CategoriesApi(rawClient, server, auth);
        Chapters = new Chapters(rawClient, server, auth);
        Episodes = new Episodes(rawClient, server, auth);
        Genres = new Genres(rawClient, server, auth);
        Library = new Library(rawClient, server, auth);
        MarketsApi = new MarketsApi(rawClient, server, auth);
        Player = new Player(rawClient, server, auth);
        Playlists = new Playlists(rawClient, server, auth);
        Search = new Search(rawClient, server, auth);
        Shows = new Shows(rawClient, server, auth);
        Tracks = new Tracks(rawClient, server, auth);
        Users = new Users(rawClient, server, auth);
    }

    public Albums Albums { get; }

    public Artists Artists { get; }

    public Audiobooks Audiobooks { get; }

    public CategoriesApi CategoriesApi { get; }

    public Chapters Chapters { get; }

    public Episodes Episodes { get; }

    public Genres Genres { get; }

    public Library Library { get; }

    public MarketsApi MarketsApi { get; }

    public Player Player { get; }

    public Playlists Playlists { get; }

    public Search Search { get; }

    public Shows Shows { get; }

    public Tracks Tracks { get; }

    public Users Users { get; }
}
