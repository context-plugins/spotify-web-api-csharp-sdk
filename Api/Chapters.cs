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

public sealed class Chapters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Chapters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// get-a-chapter
    /// </summary>
    /// <param name="id"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ChapterObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetAChapterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for a single audiobook chapter. Chapters are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<ChapterObject> GetAChapter(string id,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/chapters/{id}"),
            [new TemplateParam("id", id)],
            [new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ChapterObject>(),
            GetAChapterErrorResponse.Instance,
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
    /// get-several-chapters
    /// </summary>
    /// <param name="ids"></param>
    /// <param name="market"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ManyChapters"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetSeveralChaptersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Spotify catalog information for several audiobook chapters identified by their Spotify IDs. Chapters are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.
    /// </remarks>
    public Task<ManyChapters> GetSeveralChapters(string ids,
        string? market,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/chapters"),
            [],
            [new Param("ids", ids), new Param("market", market)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ManyChapters>(),
            GetSeveralChaptersErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
