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
using SpotifyWebApi.Models.Enums;

namespace SpotifyWebApi.Api;

public sealed class Artists
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Artists(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// check-current-user-follows
    /// </summary>
    /// <param name="type"></param>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckCurrentUserFollowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check to see if the current user is following one or more artists or other Spotify users.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckCurrentUserFollows(ItemType3 type,
        string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/following/contains"),
            [],
            [new Param("type", type), new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckCurrentUserFollowsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// follow-artists-users
    /// </summary>
    /// <param name="type"></param>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="FollowArtistsUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add the current user as a follower of one or more artists or other Spotify users.
    /// </remarks>
    public Task FollowArtistsUsers(ItemType2 type,
        string ids,
        FollowArtistsOrUsersRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/following"),
            [],
            [new Param("type", type), new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            FollowArtistsUsersErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-artist
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ArtistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnArtistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single artist identified by their unique Spotify ID.
    /// </remarks>
    public Task<ArtistObject> GetAnArtist(string id,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/artists/{id}"),
            [new TemplateParam("id", id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ArtistObject>(),
            GetAnArtistErrorResponse.Instance,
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
    /// get-an-artists-related-artists
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyArtists"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnArtistsRelatedArtistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about artists similar to a given artist. Similarity is based on analysis of the Spotify community's listening history.
    /// </remarks>
    public Task<ManyArtists> GetAnArtistsRelatedArtists(string id,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/artists/{id}/related-artists"),
            [new TemplateParam("id", id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyArtists>(),
            GetAnArtistsRelatedArtistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-an-artists-top-tracks
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyTracks"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAnArtistsTopTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information about an artist's top tracks by country.
    /// </remarks>
    public Task<ManyTracks> GetAnArtistsTopTracks(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/artists/{id}/top-tracks"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyTracks>(),
            GetAnArtistsTopTracksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-followed
    /// </summary>
    /// <param name="type"></param>
    /// <param name="after"></param>
    /// <param name="limit"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorPagedArtists"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetFollowedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current user's followed artists.
    /// </remarks>
    public Task<CursorPagedArtists> GetFollowed(ItemType1 type,
        string? after,
        int? limit = 20,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/following"),
            [],
            [new Param("type", type), new Param("after", after), new Param("limit", limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorPagedArtists>(),
            GetFollowedErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-multiple-artists
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyArtists"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetMultipleArtistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for several artists based on their Spotify IDs.
    /// </remarks>
    public Task<ManyArtists> GetMultipleArtists(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/artists"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyArtists>(),
            GetMultipleArtistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-top-artists
    /// </summary>
    /// <param name="timeRange"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingArtistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersTopArtistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current user's top artists based on calculated affinity.
    /// </remarks>
    public Task<PagingArtistObject> GetUsersTopArtists(string? timeRange = "medium_term",
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/top/artists"),
            [],
            [new Param("time_range", timeRange), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingArtistObject>(),
            GetUsersTopArtistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// unfollow-artists-users
    /// </summary>
    /// <param name="type"></param>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UnfollowArtistsUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove the current user as a follower of one or more artists or other Spotify users.
    /// </remarks>
    public Task UnfollowArtistsUsers(ItemType3 type,
        string ids,
        UnfollowArtistsOrUsersRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/following"),
            [],
            [new Param("type", type), new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            UnfollowArtistsUsersErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
