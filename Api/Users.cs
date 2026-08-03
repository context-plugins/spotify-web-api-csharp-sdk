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

public sealed class Users
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Users(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// check-if-user-follows-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckIfUserFollowsPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check to see if one or more Spotify users are following a specified playlist.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckIfUserFollowsPlaylist(string playlistId,
        string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/followers/contains"),
            [new TemplateParam("playlist_id", playlistId)],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckIfUserFollowsPlaylistErrorResponse.Instance,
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
    /// follow-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="FollowPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add the current user as a follower of a playlist.
    /// </remarks>
    public Task FollowPlaylist(string playlistId,
        PlaylistsFollowersRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/followers"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            FollowPlaylistErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-current-users-profile
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PrivateUserObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetCurrentUsersProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get detailed profile information about the current user (including the
    /// current user's username).
    /// </remarks>
    public Task<PrivateUserObject> GetCurrentUsersProfile(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PrivateUserObject>(),
            GetCurrentUsersProfileErrorResponse.Instance,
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
    /// get-list-users-playlists
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingPlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetListUsersPlaylistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the playlists owned or followed by a Spotify user.
    /// </remarks>
    public Task<PagingPlaylistObject> GetListUsersPlaylists(string userId,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users/{user_id}/playlists"),
            [new TemplateParam("user_id", userId)],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingPlaylistObject>(),
            GetListUsersPlaylistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-profile
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PublicUserObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get public profile information about a Spotify user.
    /// </remarks>
    public Task<PublicUserObject> GetUsersProfile(string userId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users/{user_id}"),
            [new TemplateParam("user_id", userId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PublicUserObject>(),
            GetUsersProfileErrorResponse.Instance,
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
    /// get-users-top-tracks
    /// </summary>
    /// <param name="timeRange"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingTrackObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersTopTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current user's top tracks based on calculated affinity.
    /// </remarks>
    public Task<PagingTrackObject> GetUsersTopTracks(string? timeRange = "medium_term",
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/top/tracks"),
            [],
            [new Param("time_range", timeRange), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingTrackObject>(),
            GetUsersTopTracksErrorResponse.Instance,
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

    /// <summary>
    /// unfollow-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UnfollowPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove the current user as a follower of a playlist.
    /// </remarks>
    public Task UnfollowPlaylist(string playlistId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/followers"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            UnfollowPlaylistErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
