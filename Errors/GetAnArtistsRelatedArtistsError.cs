using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SpotifyWebApi.Core.ErrorResponse;
using SpotifyWebApi.Core.Models;
using SpotifyWebApi.Models;

namespace SpotifyWebApi.Errors;

public sealed class GetAnArtistsRelatedArtistsError : ApiError
{
    private readonly Optional<Unauthorized1> _unauthorized1Value;

    private readonly Optional<Forbidden1> _forbidden1Value;

    private readonly Optional<TooManyRequests1> _tooManyRequests1Value;

    private GetAnArtistsRelatedArtistsError(Optional<Unauthorized1> unauthorized1Value,
        Optional<Forbidden1> forbidden1Value,
        Optional<TooManyRequests1> tooManyRequests1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorized1Value = unauthorized1Value;
        _forbidden1Value = forbidden1Value;
        _tooManyRequests1Value = tooManyRequests1Value;
    }

    private static GetAnArtistsRelatedArtistsError AsUnauthorized1(Unauthorized1 value) =>
        new(Optional<Unauthorized1>.Some(value), default, default, default);

    private static GetAnArtistsRelatedArtistsError AsForbidden1(Forbidden1 value) =>
        new(default, Optional<Forbidden1>.Some(value), default, default);

    private static GetAnArtistsRelatedArtistsError AsTooManyRequests1(TooManyRequests1 value) =>
        new(default, default, Optional<TooManyRequests1>.Some(value), default);

    private static GetAnArtistsRelatedArtistsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized1(out Unauthorized1 value) => _unauthorized1Value.TryGetValue(out value);

    public bool TryGetForbidden1(out Forbidden1 value) => _forbidden1Value.TryGetValue(out value);

    public bool TryGetTooManyRequests1(out TooManyRequests1 value) =>
        _tooManyRequests1Value.TryGetValue(out value);

    internal static Task<GetAnArtistsRelatedArtistsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized1>(response, ct).As(AsUnauthorized1),
            403 => FromJson<Forbidden1>(response, ct).As(AsForbidden1),
            429 => FromJson<TooManyRequests1>(response, ct).As(AsTooManyRequests1),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GetAnArtistsRelatedArtistsErrorResponse : IErrorResponse<GetAnArtistsRelatedArtistsError>
{
    public static GetAnArtistsRelatedArtistsErrorResponse Instance { get; } = new();

    private GetAnArtistsRelatedArtistsErrorResponse()
    {
    }

    public Task<GetAnArtistsRelatedArtistsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GetAnArtistsRelatedArtistsError.Create(response, ct);
}
