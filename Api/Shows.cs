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

public sealed class Shows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Shows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// check-users-saved-shows
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckUsersSavedShowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check if one or more shows is already saved in the current Spotify user's library.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckUsersSavedShows(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/shows/contains"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckUsersSavedShowsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-a-show
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ShowObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAShowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single show identified by its
    /// unique Spotify ID.
    /// </remarks>
    public Task<ShowObject> GetAShow(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/shows/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ShowObject>(),
            GetAShowErrorResponse.Instance,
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
    /// get-multiple-shows
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManySimplifiedShows"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetMultipleShowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for several shows based on their Spotify IDs.
    /// </remarks>
    public Task<ManySimplifiedShows> GetMultipleShows(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/shows"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManySimplifiedShows>(),
            GetMultipleShowsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-saved-shows
    /// </summary>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSavedShowObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersSavedShowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of shows saved in the current Spotify user's library. Optional parameters can be used to limit the number of shows returned.
    /// </remarks>
    public Task<PagingSavedShowObject> GetUsersSavedShows(int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/shows"),
            [],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSavedShowObject>(),
            GetUsersSavedShowsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// remove-shows-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveShowsUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete one or more shows from current Spotify user's library.
    /// </remarks>
    public Task RemoveShowsUser(string ids,
        string? market,
        RemoveShowsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/shows"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            RemoveShowsUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// save-shows-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SaveShowsUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Save one or more shows to current Spotify user's library.
    /// </remarks>
    public Task SaveShowsUser(string ids,
        SaveShowsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/shows"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            SaveShowsUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
