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

public sealed class Tracks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Tracks(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// check-users-saved-tracks
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CheckUsersSavedTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Check if one or more tracks is already saved in the current Spotify user's 'Your Music' library.
    /// </remarks>
    public Task<IReadOnlyList<bool>> CheckUsersSavedTracks(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/tracks/contains"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<bool>>(),
            CheckUsersSavedTracksErrorResponse.Instance,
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
    /// get-audio-analysis
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AudioAnalysisObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAudioAnalysisError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a low-level audio analysis for a track in the Spotify catalog. The audio analysis describes the track’s structure and musical content, including rhythm, pitch, and timbre.
    /// </remarks>
    public Task<AudioAnalysisObject> GetAudioAnalysis(string id,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audio-analysis/{id}"),
            [new TemplateParam("id", id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AudioAnalysisObject>(),
            GetAudioAnalysisErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-audio-features
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AudioFeaturesObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAudioFeaturesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get audio feature information for a single track identified by its unique
    /// Spotify ID.
    /// </remarks>
    public Task<AudioFeaturesObject> GetAudioFeatures(string id,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audio-features/{id}"),
            [new TemplateParam("id", id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AudioFeaturesObject>(),
            GetAudioFeaturesErrorResponse.Instance,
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
    /// get-recommendations
    /// </summary>
    /// <param name="market"></param>
    /// <param name="seedArtists"></param>
    /// <param name="seedGenres"></param>
    /// <param name="seedTracks"></param>
    /// <param name="minAcousticness"></param>
    /// <param name="maxAcousticness"></param>
    /// <param name="targetAcousticness"></param>
    /// <param name="minDanceability"></param>
    /// <param name="maxDanceability"></param>
    /// <param name="targetDanceability"></param>
    /// <param name="minDurationMs"></param>
    /// <param name="maxDurationMs"></param>
    /// <param name="targetDurationMs"></param>
    /// <param name="minEnergy"></param>
    /// <param name="maxEnergy"></param>
    /// <param name="targetEnergy"></param>
    /// <param name="minInstrumentalness"></param>
    /// <param name="maxInstrumentalness"></param>
    /// <param name="targetInstrumentalness"></param>
    /// <param name="minKey"></param>
    /// <param name="maxKey"></param>
    /// <param name="targetKey"></param>
    /// <param name="minLiveness"></param>
    /// <param name="maxLiveness"></param>
    /// <param name="targetLiveness"></param>
    /// <param name="minLoudness"></param>
    /// <param name="maxLoudness"></param>
    /// <param name="targetLoudness"></param>
    /// <param name="minMode"></param>
    /// <param name="maxMode"></param>
    /// <param name="targetMode"></param>
    /// <param name="minPopularity"></param>
    /// <param name="maxPopularity"></param>
    /// <param name="targetPopularity"></param>
    /// <param name="minSpeechiness"></param>
    /// <param name="maxSpeechiness"></param>
    /// <param name="targetSpeechiness"></param>
    /// <param name="minTempo"></param>
    /// <param name="maxTempo"></param>
    /// <param name="targetTempo"></param>
    /// <param name="minTimeSignature"></param>
    /// <param name="maxTimeSignature"></param>
    /// <param name="targetTimeSignature"></param>
    /// <param name="minValence"></param>
    /// <param name="maxValence"></param>
    /// <param name="targetValence"></param>
    /// <param name="limit"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecommendationsObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetRecommendationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Recommendations are generated based on the available information for a given seed entity and matched against similar artists and tracks. If there is sufficient information about the provided seeds, a list of tracks will be returned together with pool size details.
    /// <para>
    /// For artists and tracks that are very new or obscure there might not be enough data to generate a list of tracks.
    /// </para>
    /// </remarks>
    public Task<RecommendationsObject> GetRecommendations(string? market,
        string? seedArtists,
        string? seedGenres,
        string? seedTracks,
        double? minAcousticness,
        double? maxAcousticness,
        double? targetAcousticness,
        double? minDanceability,
        double? maxDanceability,
        double? targetDanceability,
        int? minDurationMs,
        int? maxDurationMs,
        int? targetDurationMs,
        double? minEnergy,
        double? maxEnergy,
        double? targetEnergy,
        double? minInstrumentalness,
        double? maxInstrumentalness,
        double? targetInstrumentalness,
        int? minKey,
        int? maxKey,
        int? targetKey,
        double? minLiveness,
        double? maxLiveness,
        double? targetLiveness,
        double? minLoudness,
        double? maxLoudness,
        double? targetLoudness,
        int? minMode,
        int? maxMode,
        int? targetMode,
        int? minPopularity,
        int? maxPopularity,
        int? targetPopularity,
        double? minSpeechiness,
        double? maxSpeechiness,
        double? targetSpeechiness,
        double? minTempo,
        double? maxTempo,
        double? targetTempo,
        int? minTimeSignature,
        int? maxTimeSignature,
        int? targetTimeSignature,
        double? minValence,
        double? maxValence,
        double? targetValence,
        int? limit = 20,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/recommendations"),
            [],
            [new Param("limit", limit),
                new Param("market", market),
                new Param("seed_artists", seedArtists),
                new Param("seed_genres", seedGenres),
                new Param("seed_tracks", seedTracks),
                new Param("min_acousticness", minAcousticness),
                new Param("max_acousticness", maxAcousticness),
                new Param("target_acousticness", targetAcousticness),
                new Param("min_danceability", minDanceability),
                new Param("max_danceability", maxDanceability),
                new Param("target_danceability", targetDanceability),
                new Param("min_duration_ms", minDurationMs),
                new Param("max_duration_ms", maxDurationMs),
                new Param("target_duration_ms", targetDurationMs),
                new Param("min_energy", minEnergy),
                new Param("max_energy", maxEnergy),
                new Param("target_energy", targetEnergy),
                new Param("min_instrumentalness", minInstrumentalness),
                new Param("max_instrumentalness", maxInstrumentalness),
                new Param("target_instrumentalness", targetInstrumentalness),
                new Param("min_key", minKey),
                new Param("max_key", maxKey),
                new Param("target_key", targetKey),
                new Param("min_liveness", minLiveness),
                new Param("max_liveness", maxLiveness),
                new Param("target_liveness", targetLiveness),
                new Param("min_loudness", minLoudness),
                new Param("max_loudness", maxLoudness),
                new Param("target_loudness", targetLoudness),
                new Param("min_mode", minMode),
                new Param("max_mode", maxMode),
                new Param("target_mode", targetMode),
                new Param("min_popularity", minPopularity),
                new Param("max_popularity", maxPopularity),
                new Param("target_popularity", targetPopularity),
                new Param("min_speechiness", minSpeechiness),
                new Param("max_speechiness", maxSpeechiness),
                new Param("target_speechiness", targetSpeechiness),
                new Param("min_tempo", minTempo),
                new Param("max_tempo", maxTempo),
                new Param("target_tempo", targetTempo),
                new Param("min_time_signature", minTimeSignature),
                new Param("max_time_signature", maxTimeSignature),
                new Param("target_time_signature", targetTimeSignature),
                new Param("min_valence", minValence),
                new Param("max_valence", maxValence),
                new Param("target_valence", targetValence)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecommendationsObject>(),
            GetRecommendationsErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-several-audio-features
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyAudioFeatures"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetSeveralAudioFeaturesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get audio features for multiple tracks based on their Spotify IDs.
    /// </remarks>
    public Task<ManyAudioFeatures> GetSeveralAudioFeatures(string ids,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/audio-features"),
            [],
            [new Param("ids", ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyAudioFeatures>(),
            GetSeveralAudioFeaturesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-several-tracks
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyTracks"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetSeveralTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for multiple tracks based on their Spotify IDs.
    /// </remarks>
    public Task<ManyTracks> GetSeveralTracks(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/tracks"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyTracks>(),
            GetSeveralTracksErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-track
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrackObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetTrackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single track identified by its
    /// unique Spotify ID.
    /// </remarks>
    public Task<TrackObject> GetTrack(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/tracks/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrackObject>(),
            GetTrackErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-users-saved-tracks
    /// </summary>
    /// <param name="market"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagingSavedTrackObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetUsersSavedTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the songs saved in the current Spotify user's 'Your Music' library.
    /// </remarks>
    public Task<PagingSavedTrackObject> GetUsersSavedTracks(string? market,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/tracks"),
            [],
            [new Param("market", market), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagingSavedTrackObject>(),
            GetUsersSavedTracksErrorResponse.Instance,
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
    /// remove-tracks-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="RemoveTracksUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove one or more tracks from the current user's 'Your Music' library.
    /// </remarks>
    public Task RemoveTracksUser(string ids,
        RemoveTracksRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/tracks"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            RemoveTracksUserErrorResponse.Instance,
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
    /// save-tracks-user
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="body"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SaveTracksUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Save one or more tracks to the current user's 'Your Music' library.
    /// </remarks>
    public Task SaveTracksUser(string ids,
        SaveTracksRequest? body,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/me/tracks"),
            [],
            [new Param("ids", ids)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(body),
            VoidResponse.Instance,
            SaveTracksUserErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
