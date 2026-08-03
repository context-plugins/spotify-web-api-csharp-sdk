using System;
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

namespace SpotifyWebApi.Api;

public sealed class Episodes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Episodes(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// check-users-saved-episodes
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckUsersSavedEpisodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check if one or more episodes is already saved in the current Spotify user's 'Your Episodes' library.&lt;br/&gt;
    /// This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our <see href="https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer">developer community forum</see>..
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckUsersSavedEpisodes(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/episodes/contains"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckUsersSavedEpisodesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-a-shows-episodes
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSimplifiedEpisodeObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAShowsEpisodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about an show’s episodes. Optional parameters can be used to limit the number of episodes returned.
    /// </remarks>
    public Task<PagingSimplifiedEpisodeObject> GetAShowsEpisodes(string id,
        string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/shows/{id}/episodes"),
            [new TemplateParam("id", id)],
            [new Param("market", market), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSimplifiedEpisodeObject>(),
            GetAShowsEpisodesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-episode
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EpisodeObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnEpisodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single episode identified by its
    /// unique Spotify ID.
    /// </remarks>
    public Task<EpisodeObject> GetAnEpisode(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/episodes/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EpisodeObject>(),
            GetAnEpisodeErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-multiple-episodes
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyEpisodes"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetMultipleEpisodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for several episodes based on their Spotify IDs.
    /// </remarks>
    public Task<ManyEpisodes> GetMultipleEpisodes(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/episodes"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyEpisodes>(),
            GetMultipleEpisodesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-saved-episodes
    /// </summary>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSavedEpisodeObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersSavedEpisodesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the episodes saved in the current Spotify user's library.&lt;br/&gt;
    /// This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our <see href="https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer">developer community forum</see>.
    /// </remarks>
    public Task<PagingSavedEpisodeObject> GetUsersSavedEpisodes(string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/episodes"),
            [],
            [new Param("market", market), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSavedEpisodeObject>(),
            GetUsersSavedEpisodesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// remove-episodes-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveEpisodesUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more episodes from the current user's library.&lt;br/&gt;
    /// This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our <see href="https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer">developer community forum</see>.
    /// </remarks>
    public Task RemoveEpisodesUser(string ids,
        RemoveEpisodesRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/episodes"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            RemoveEpisodesUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// save-episodes-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SaveEpisodesUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Save one or more episodes to the current user's library.&lt;br/&gt;
    /// This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our <see href="https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer">developer community forum</see>.
    /// </remarks>
    public Task SaveEpisodesUser(string ids,
        SaveEpisodesRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/episodes"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            SaveEpisodesUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
