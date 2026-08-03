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

public sealed class Albums
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Albums(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// check-users-saved-albums
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckUsersSavedAlbumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check if one or more albums is already saved in the current Spotify user's 'Your Music' library.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckUsersSavedAlbums(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/albums/contains"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckUsersSavedAlbumsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-album
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AlbumObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnAlbumError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single album.
    /// </remarks>
    public Task<AlbumObject> GetAnAlbum(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/albums/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AlbumObject>(),
            GetAnAlbumErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-albums-tracks
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSimplifiedTrackObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnAlbumsTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about an album’s tracks.
    /// Optional parameters can be used to limit the number of tracks returned.
    /// </remarks>
    public Task<PagingSimplifiedTrackObject> GetAnAlbumsTracks(string id,
        string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/albums/{id}/tracks"),
            [new TemplateParam("id", id)],
            [new Param("market", market), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSimplifiedTrackObject>(),
            GetAnAlbumsTracksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-artists-albums
    /// </summary>
    /// <param name="id"></param>
    /// <param name="includeGroups"></param>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingArtistDiscographyAlbumObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnArtistsAlbumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about an artist's albums.
    /// </remarks>
    public Task<PagingArtistDiscographyAlbumObject> GetAnArtistsAlbums(string id,
        string? includeGroups,
        string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/artists/{id}/albums"),
            [new TemplateParam("id", id)],
            [new Param("include_groups", includeGroups),
                new Param("market", market),
                new Param("limit", limit),
                new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingArtistDiscographyAlbumObject>(),
            GetAnArtistsAlbumsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-multiple-albums
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyAlbums"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetMultipleAlbumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for multiple albums identified by their Spotify IDs.
    /// </remarks>
    public Task<ManyAlbums> GetMultipleAlbums(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/albums"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyAlbums>(),
            GetMultipleAlbumsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-new-releases
    /// </summary>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagedAlbums"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetNewReleasesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of new album releases featured in Spotify (shown, for example, on a Spotify player’s “Browse” tab).
    /// </remarks>
    public Task<PagedAlbums> GetNewReleases(int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/browse/new-releases"),
            [],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagedAlbums>(),
            GetNewReleasesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-saved-albums
    /// </summary>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSavedAlbumObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersSavedAlbumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the albums saved in the current Spotify user's 'Your Music' library.
    /// </remarks>
    public Task<PagingSavedAlbumObject> GetUsersSavedAlbums(string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/albums"),
            [],
            [new Param("limit", limit), new Param("offset", offset), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSavedAlbumObject>(),
            GetUsersSavedAlbumsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// remove-albums-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveAlbumsUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more albums from the current user's 'Your Music' library.
    /// </remarks>
    public Task RemoveAlbumsUser(string ids,
        RemoveAlbumsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/albums"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            RemoveAlbumsUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// save-albums-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SaveAlbumsUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Save one or more albums to the current user's 'Your Music' library.
    /// </remarks>
    public Task SaveAlbumsUser(string ids,
        SaveAlbumsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/albums"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            SaveAlbumsUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
