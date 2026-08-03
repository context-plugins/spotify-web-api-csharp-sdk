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

public sealed class Playlists
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Playlists(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// add-tracks-to-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="position"></param>
    /// <param name="uris"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaylistSnapshotId"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="AddTracksToPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add one or more items to a user's playlist.
    /// </remarks>
    public Task<PlaylistSnapshotId> AddTracksToPlaylist(string playlistId,
        int? position,
        string? uris,
        PlaylistsTracksRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/tracks"),
            [new TemplateParam("playlist_id", playlistId)],
            [new Param("position", position), new Param("uris", uris)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<PlaylistSnapshotId>(),
            AddTracksToPlaylistErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// change-playlist-details
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ChangePlaylistDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Change a playlist's name and public/private state. (The user must, of
    /// course, own the playlist.)
    /// </remarks>
    public Task ChangePlaylistDetails(string playlistId,
        PlaylistsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            ChangePlaylistDetailsErrorResponse.Instance,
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
    /// create-playlist
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CreatePlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a playlist for a Spotify user. (The playlist will be empty until
    /// you <see href="https://developer.spotify.com/documentation/web-api/reference/add-tracks-to-playlist">add tracks</see>.)
    /// Each user is generally limited to a maximum of 11000 playlists.
    /// </remarks>
    public Task<PlaylistObject> CreatePlaylist(string userId,
        UsersPlaylistsRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/users/{user_id}/playlists"),
            [new TemplateParam("user_id", userId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(body),
            JsonResponse.Create<PlaylistObject>(),
            CreatePlaylistErrorResponse.Instance,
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
    /// get-a-categories-playlists
    /// </summary>
    /// <param name="categoryId"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingFeaturedPlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetACategoriesPlaylistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of Spotify playlists tagged with a particular category.
    /// </remarks>
    public Task<PagingFeaturedPlaylistObject> GetACategoriesPlaylists(string categoryId,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/browse/categories/{category_id}/playlists"),
            [new TemplateParam("category_id", categoryId)],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingFeaturedPlaylistObject>(),
            GetACategoriesPlaylistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-a-list-of-current-users-playlists
    /// </summary>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingPlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAListOfCurrentUsersPlaylistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the playlists owned or followed by the current Spotify
    /// user.
    /// </remarks>
    public Task<PagingPlaylistObject> GetAListOfCurrentUsersPlaylists(int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/playlists"),
            [],
            [new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingPlaylistObject>(),
            GetAListOfCurrentUsersPlaylistsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-featured-playlists
    /// </summary>
    /// <param name="locale"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingFeaturedPlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetFeaturedPlaylistsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of Spotify featured playlists (shown, for example, on a Spotify player's 'Browse' tab).
    /// </remarks>
    public Task<PagingFeaturedPlaylistObject> GetFeaturedPlaylists(string? locale,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/browse/featured-playlists"),
            [],
            [new Param("locale", locale), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingFeaturedPlaylistObject>(),
            GetFeaturedPlaylistsErrorResponse.Instance,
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
    /// get-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="market"></param>
    /// <param name="fields"></param>
    /// <param name="additionalTypes"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaylistObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a playlist owned by a Spotify user.
    /// </remarks>
    public Task<PlaylistObject> GetPlaylist(string playlistId,
        string? market,
        string? fields,
        string? additionalTypes,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}"),
            [new TemplateParam("playlist_id", playlistId)],
            [new Param("market", market),
                new Param("fields", fields),
                new Param("additional_types", additionalTypes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlaylistObject>(),
            GetPlaylistErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-playlist-cover
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ImageObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetPlaylistCoverError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the current image associated with a specific playlist.
    /// </remarks>
    public Task<IReadOnlyList<ImageObject>> GetPlaylistCover(string playlistId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/images"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ImageObject>>(),
            GetPlaylistCoverErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-playlists-tracks
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="market"></param>
    /// <param name="fields"></param>
    /// <param name="additionalTypes"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingPlaylistTrackObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetPlaylistsTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get full details of the items of a playlist owned by a Spotify user.
    /// </remarks>
    public Task<PagingPlaylistTrackObject> GetPlaylistsTracks(string playlistId,
        string? market,
        string? fields,
        string? additionalTypes,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/tracks"),
            [new TemplateParam("playlist_id", playlistId)],
            [new Param("market", market),
                new Param("fields", fields),
                new Param("limit", limit),
                new Param("offset", offset),
                new Param("additional_types", additionalTypes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingPlaylistTrackObject>(),
            GetPlaylistsTracksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// remove-tracks-playlist
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaylistSnapshotId"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveTracksPlaylistError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more items from a user's playlist.
    /// </remarks>
    public Task<PlaylistSnapshotId> RemoveTracksPlaylist(string playlistId,
        PlaylistsTracksRequest2? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/tracks"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            JsonResponse.Create<PlaylistSnapshotId>(),
            RemoveTracksPlaylistErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// reorder-or-replace-playlists-tracks
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="uris"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlaylistSnapshotId"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ReorderOrReplacePlaylistsTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Either reorder or replace items in a playlist depending on the request's parameters.
    /// To reorder items, include <c>range_start</c>, <c>insert_before</c>, <c>range_length</c> and <c>snapshot_id</c> in the request's body.
    /// To replace items, include <c>uris</c> as either a query parameter or in the request's body.
    /// Replacing items in a playlist will overwrite its existing items. This operation can be used for replacing or clearing items in a playlist.
    /// &lt;br/&gt;
    /// <b>Note</b>: Replace and reorder are mutually exclusive operations which share the same endpoint, but have different parameters.
    /// These operations can't be applied together in a single request.
    /// </remarks>
    public Task<PlaylistSnapshotId> ReorderOrReplacePlaylistsTracks(string playlistId,
        string? uris,
        PlaylistsTracksRequest1? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/tracks"),
            [new TemplateParam("playlist_id", playlistId)],
            [new Param("uris", uris)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            JsonResponse.Create<PlaylistSnapshotId>(),
            ReorderOrReplacePlaylistsTracksErrorResponse.Instance,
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

    /// <summary>
    /// upload-custom-playlist-cover
    /// </summary>
    /// <param name="playlistId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="UploadCustomPlaylistCoverError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replace the image used to represent a specific playlist.
    /// </remarks>
    public Task UploadCustomPlaylistCover(string playlistId,
        object body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/playlists/{playlist_id}/images"),
            [new TemplateParam("playlist_id", playlistId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            UploadCustomPlaylistCoverErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
