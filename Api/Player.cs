using System;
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

public sealed class Player
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Player(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// add-to-queue
    /// </summary>
    /// <param name="uri"></param>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="AddToQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add an item to the end of the user's current playback queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task AddToQueue(string uri,
        string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/queue"),
            [],
            [new Param("uri", uri), new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            AddToQueueErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-a-users-available-devices
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyDevices"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAUsersAvailableDevicesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get information about a user’s available Spotify Connect devices. Some device models are not supported and will not be listed in the API response.
    /// </remarks>
    public Task<ManyDevices> GetAUsersAvailableDevices(RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/devices"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyDevices>(),
            GetAUsersAvailableDevicesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-information-about-the-users-current-playback
    /// </summary>
    /// <param name="market"></param>
    /// <param name="additionalTypes"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CurrentlyPlayingContextObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetInformationAboutTheUsersCurrentPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get information about the user’s current playback state, including track or episode, progress, and active device.
    /// </remarks>
    public Task<CurrentlyPlayingContextObject> GetInformationAboutTheUsersCurrentPlayback(string? market,
        string? additionalTypes,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player"),
            [],
            [new Param("market", market), new Param("additional_types", additionalTypes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CurrentlyPlayingContextObject>(),
            GetInformationAboutTheUsersCurrentPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-queue
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="QueueObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the list of objects that make up the user's queue.
    /// </remarks>
    public Task<QueueObject> GetQueue(RequestOptions? requestOptions = null, CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/queue"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<QueueObject>(),
            GetQueueErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-recently-played
    /// </summary>
    /// <param name="after"></param>
    /// <param name="before"></param>
    /// <param name="limit"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorPagingPlayHistoryObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetRecentlyPlayedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get tracks from the current user's recently played tracks.
    /// _<b>Note</b>: Currently doesn't support podcast episodes._
    /// </remarks>
    public Task<CursorPagingPlayHistoryObject> GetRecentlyPlayed(long? after,
        int? before,
        int? limit = 20,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/recently-played"),
            [],
            [new Param("limit", limit), new Param("after", after), new Param("before", before)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorPagingPlayHistoryObject>(),
            GetRecentlyPlayedErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-the-users-currently-playing-track
    /// </summary>
    /// <param name="market"></param>
    /// <param name="additionalTypes"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CurrentlyPlayingObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetTheUsersCurrentlyPlayingTrackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the object currently being played on the user's Spotify account.
    /// </remarks>
    public Task<CurrentlyPlayingObject> GetTheUsersCurrentlyPlayingTrack(string? market,
        string? additionalTypes,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/currently-playing"),
            [],
            [new Param("market", market), new Param("additional_types", additionalTypes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CurrentlyPlayingObject>(),
            GetTheUsersCurrentlyPlayingTrackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// pause-a-users-playback
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="PauseAUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pause playback on the user's account. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task PauseAUsersPlayback(string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/pause"),
            [],
            [new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            PauseAUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// seek-to-position-in-currently-playing-track
    /// </summary>
    /// <param name="positionMs"></param>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SeekToPositionInCurrentlyPlayingTrackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Seeks to the given position in the user’s currently playing track. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task SeekToPositionInCurrentlyPlayingTrack(int positionMs,
        string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/seek"),
            [],
            [new Param("position_ms", positionMs), new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SeekToPositionInCurrentlyPlayingTrackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// set-repeat-mode-on-users-playback
    /// </summary>
    /// <param name="state"></param>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SetRepeatModeOnUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Set the repeat mode for the user's playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task SetRepeatModeOnUsersPlayback(string state,
        string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/repeat"),
            [],
            [new Param("state", state), new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SetRepeatModeOnUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// set-volume-for-users-playback
    /// </summary>
    /// <param name="volumePercent"></param>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SetVolumeForUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Set the volume for the user’s current playback device. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task SetVolumeForUsersPlayback(int volumePercent,
        string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/volume"),
            [],
            [new Param("volume_percent", volumePercent), new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SetVolumeForUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// skip-users-playback-to-next-track
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SkipUsersPlaybackToNextTrackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Skips to next track in the user’s queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task SkipUsersPlaybackToNextTrack(string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/next"),
            [],
            [new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SkipUsersPlaybackToNextTrackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// skip-users-playback-to-previous-track
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SkipUsersPlaybackToPreviousTrackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Skips to previous track in the user’s queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task SkipUsersPlaybackToPreviousTrack(string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/previous"),
            [],
            [new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            SkipUsersPlaybackToPreviousTrackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// start-a-users-playback
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="StartAUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Start a new context or resume current playback on the user's active device. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task StartAUsersPlayback(string? deviceId,
        StartOrResumePlaybackRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/play"),
            [],
            [new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            StartAUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// toggle-shuffle-for-users-playback
    /// </summary>
    /// <param name="state"></param>
    /// <param name="deviceId"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="ToggleShuffleForUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Toggle shuffle on or off for user’s playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task ToggleShuffleForUsersPlayback(bool state,
        string? deviceId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player/shuffle"),
            [],
            [new Param("state", state), new Param("device_id", deviceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ToggleShuffleForUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// transfer-a-users-playback
    /// </summary>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="TransferAUsersPlaybackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Transfer playback to a new device and optionally begin playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.
    /// </remarks>
    public Task TransferAUsersPlayback(MePlayerRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/player"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            TransferAUsersPlaybackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
