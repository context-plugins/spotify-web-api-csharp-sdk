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

public sealed class CategoriesApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CategoriesApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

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
    /// get-a-category
    /// </summary>
    /// <param name="categoryId"></param>
    /// <param name="locale"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CategoryObject"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetACategoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a single category used to tag items in Spotify (on, for example, the Spotify player’s “Browse” tab).
    /// </remarks>
    public Task<CategoryObject> GetACategory(string categoryId,
        string? locale,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/browse/categories/{category_id}"),
            [new TemplateParam("category_id", categoryId)],
            [new Param("locale", locale)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CategoryObject>(),
            GetACategoryErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);

    /// <summary>
    /// get-categories
    /// </summary>
    /// <param name="locale"></param>
    /// <param name="limit"></param>
    /// <param name="offset"></param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PagedCategories"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GetCategoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of categories used to tag items in Spotify (on, for example, the Spotify player’s “Browse” tab).
    /// </remarks>
    public Task<PagedCategories> GetCategories(string? locale,
        int? limit = 20,
        int? offset = 0,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/browse/categories"),
            [],
            [new Param("locale", locale), new Param("limit", limit), new Param("offset", offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PagedCategories>(),
            GetCategoriesErrorResponse.Instance,
            [_auth.Oauth20],
            requestOptions,
            ct);
}
