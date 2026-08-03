using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SpotifyWebApi.Core;
using SpotifyWebApi.Core.Exceptions;
using SpotifyWebApi.Core.Models;
using SpotifyWebApi.Core.Request;
using SpotifyWebApi.Core.Response;
using SpotifyWebApi.Errors;
using SpotifyWebApi.Models;
using SpotifyWebApi.Models.Enums;

namespace SpotifyWebApi.Api;

public sealed class Search
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Search(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// search
    /// </summary>
    /// <param name="q"></param>
    /// <param name="type"></param>
    /// <param name="market"></param>
    /// <param name="includeExternal"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchItems"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about albums, artists, playlists, tracks, shows, episodes or audiobooks
    /// that match a keyword string. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<SearchItems> SearchInvoke(string q,
        IReadOnlyList<Itemtype> type,
        string? market,
        IncludeExternal? includeExternal,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/search"),
            [],
            [new Param("q", q),
                new Param("type", type),
                new Param("market", market),
                new Param("limit", limit),
                new Param("offset", offset),
                new Param("include_external", includeExternal)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SearchItems>(),
            SearchErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
