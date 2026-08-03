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

public sealed class Audiobooks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Audiobooks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// check-users-saved-audiobooks
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckUsersSavedAudiobooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check if one or more audiobooks are already saved in the current Spotify user's library.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckUsersSavedAudiobooks(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/audiobooks/contains"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckUsersSavedAudiobooksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-audiobook
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AudiobookObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnAudiobookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single audiobook. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<AudiobookObject> GetAnAudiobook(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audiobooks/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AudiobookObject>(),
            GetAnAudiobookErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-audiobook-chapters
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSimplifiedChapterObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAudiobookChaptersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about an audiobook's chapters. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<PagingSimplifiedChapterObject> GetAudiobookChapters(string id,
        string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audiobooks/{id}/chapters"),
            [new TemplateParam("id", id)],
            [new Param("market", market), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSimplifiedChapterObject>(),
            GetAudiobookChaptersErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-multiple-audiobooks
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyAudiobooks"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetMultipleAudiobooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for several audiobooks identified by their Spotify IDs. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<ManyAudiobooks> GetMultipleAudiobooks(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audiobooks"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyAudiobooks>(),
            GetMultipleAudiobooksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-saved-audiobooks
    /// </summary>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSavedAudiobookObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersSavedAudiobooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the audiobooks saved in the current Spotify user's 'Your Music' library.
    /// </remarks>
    public Task<PagingSavedAudiobookObject> GetUsersSavedAudiobooks(int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/audiobooks"),
            [],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSavedAudiobookObject>(),
            GetUsersSavedAudiobooksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// remove-audiobooks-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveAudiobooksUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more audiobooks from the Spotify user's library.
    /// </remarks>
    public Task RemoveAudiobooksUser(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/audiobooks"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RemoveAudiobooksUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// save-audiobooks-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SaveAudiobooksUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Save one or more audiobooks to the current Spotify user's library.
    /// </remarks>
    public Task SaveAudiobooksUser(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/audiobooks"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SaveAudiobooksUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
