# Reference

> Source: [SpotifyWebApiClient](SpotifyWebApiClient.cs)

## Albums

> Source: [Albums](Api/Albums.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedAlbums(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more albums is already saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.CheckUsersSavedAlbums(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedAlbumsError](Errors/CheckUsersSavedAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AlbumObject&gt; GetAnAlbum(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single album.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetAnAlbum(id, market);
    // TODO: Handle 'response' of type AlbumObject
}
catch (SdkException<GetAnAlbumError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnAlbumError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AlbumObject](Models/AlbumObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnAlbumError](Errors/GetAnAlbumError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedTrackObject&gt; GetAnAlbumsTracks(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an album’s tracks.
Optional parameters can be used to limit the number of tracks returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetAnAlbumsTracks(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedTrackObject
}
catch (SdkException<GetAnAlbumsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnAlbumsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedTrackObject](Models/PagingSimplifiedTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnAlbumsTracksError](Errors/GetAnAlbumsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingArtistDiscographyAlbumObject&gt; GetAnArtistsAlbums(string id, string? includeGroups, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an artist's albums.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetAnArtistsAlbums(id, includeGroups, market);
    // TODO: Handle 'response' of type PagingArtistDiscographyAlbumObject
}
catch (SdkException<GetAnArtistsAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistsAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>includeGroups</code> | <code>string?</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingArtistDiscographyAlbumObject](Models/PagingArtistDiscographyAlbumObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistsAlbumsError](Errors/GetAnArtistsAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyAlbums&gt; GetMultipleAlbums(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for multiple albums identified by their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetMultipleAlbums(ids, market);
    // TODO: Handle 'response' of type ManyAlbums
}
catch (SdkException<GetMultipleAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetMultipleAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyAlbums](Models/ManyAlbums.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetMultipleAlbumsError](Errors/GetMultipleAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagedAlbums&gt; GetNewReleases(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of new album releases featured in Spotify (shown, for example, on a Spotify player’s “Browse” tab).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetNewReleases();
    // TODO: Handle 'response' of type PagedAlbums
}
catch (SdkException<GetNewReleasesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetNewReleasesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagedAlbums](Models/PagedAlbums.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetNewReleasesError](Errors/GetNewReleasesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedAlbumObject&gt; GetUsersSavedAlbums(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the albums saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Albums.GetUsersSavedAlbums(market);
    // TODO: Handle 'response' of type PagingSavedAlbumObject
}
catch (SdkException<GetUsersSavedAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedAlbumObject](Models/PagingSavedAlbumObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedAlbumsError](Errors/GetUsersSavedAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAlbumsUser(string ids, RemoveAlbumsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more albums from the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Albums.RemoveAlbumsUser(ids, body);
}
catch (SdkException<RemoveAlbumsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveAlbumsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveAlbumsRequest?](Models/RemoveAlbumsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveAlbumsUserError](Errors/RemoveAlbumsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveAlbumsUser(string ids, SaveAlbumsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more albums to the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Albums.SaveAlbumsUser(ids, body);
}
catch (SdkException<SaveAlbumsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveAlbumsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveAlbumsRequest?](Models/SaveAlbumsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveAlbumsUserError](Errors/SaveAlbumsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Artists

> Source: [Artists](Api/Artists.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckCurrentUserFollows(ItemType3 type, string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check to see if the current user is following one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.CheckCurrentUserFollows(type, ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckCurrentUserFollowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckCurrentUserFollowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckCurrentUserFollowsError](Errors/CheckCurrentUserFollowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FollowArtistsUsers(ItemType2 type, string ids, FollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Artists.FollowArtistsUsers(type, ids, body);
}
catch (SdkException<FollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type FollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType2](Models/Enums/ItemType2.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[FollowArtistsOrUsersRequest?](Models/FollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[FollowArtistsUsersError](Errors/FollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ArtistObject&gt; GetAnArtist(string id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single artist identified by their unique Spotify ID.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetAnArtist(id);
    // TODO: Handle 'response' of type ArtistObject
}
catch (SdkException<GetAnArtistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ArtistObject](Models/ArtistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistError](Errors/GetAnArtistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingArtistDiscographyAlbumObject&gt; GetAnArtistsAlbums(string id, string? includeGroups, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an artist's albums.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetAnArtistsAlbums(id, includeGroups, market);
    // TODO: Handle 'response' of type PagingArtistDiscographyAlbumObject
}
catch (SdkException<GetAnArtistsAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistsAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>includeGroups</code> | <code>string?</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingArtistDiscographyAlbumObject](Models/PagingArtistDiscographyAlbumObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistsAlbumsError](Errors/GetAnArtistsAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyArtists&gt; GetAnArtistsRelatedArtists(string id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about artists similar to a given artist. Similarity is based on analysis of the Spotify community's listening history.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetAnArtistsRelatedArtists(id);
    // TODO: Handle 'response' of type ManyArtists
}
catch (SdkException<GetAnArtistsRelatedArtistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistsRelatedArtistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyArtists](Models/ManyArtists.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistsRelatedArtistsError](Errors/GetAnArtistsRelatedArtistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyTracks&gt; GetAnArtistsTopTracks(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an artist's top tracks by country.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetAnArtistsTopTracks(id, market);
    // TODO: Handle 'response' of type ManyTracks
}
catch (SdkException<GetAnArtistsTopTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistsTopTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyTracks](Models/ManyTracks.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistsTopTracksError](Errors/GetAnArtistsTopTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorPagedArtists&gt; GetFollowed(ItemType1 type, string? after, int? limit = 20, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's followed artists.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetFollowed(type, after);
    // TODO: Handle 'response' of type CursorPagedArtists
}
catch (SdkException<GetFollowedError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetFollowedError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType1](Models/Enums/ItemType1.cs)</code> | - |
| <code>after</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorPagedArtists](Models/CursorPagedArtists.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetFollowedError](Errors/GetFollowedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyArtists&gt; GetMultipleArtists(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for several artists based on their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetMultipleArtists(ids);
    // TODO: Handle 'response' of type ManyArtists
}
catch (SdkException<GetMultipleArtistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetMultipleArtistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyArtists](Models/ManyArtists.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetMultipleArtistsError](Errors/GetMultipleArtistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingArtistObject&gt; GetUsersTopArtists(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top artists based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Artists.GetUsersTopArtists();
    // TODO: Handle 'response' of type PagingArtistObject
}
catch (SdkException<GetUsersTopArtistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopArtistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingArtistObject](Models/PagingArtistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopArtistsError](Errors/GetUsersTopArtistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnfollowArtistsUsers(ItemType3 type, string ids, UnfollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Artists.UnfollowArtistsUsers(type, ids, body);
}
catch (SdkException<UnfollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UnfollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[UnfollowArtistsOrUsersRequest?](Models/UnfollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UnfollowArtistsUsersError](Errors/UnfollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Audiobooks

> Source: [Audiobooks](Api/Audiobooks.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedAudiobooks(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more audiobooks are already saved in the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audiobooks.CheckUsersSavedAudiobooks(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedAudiobooksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedAudiobooksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedAudiobooksError](Errors/CheckUsersSavedAudiobooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AudiobookObject&gt; GetAnAudiobook(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single audiobook. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audiobooks.GetAnAudiobook(id, market);
    // TODO: Handle 'response' of type AudiobookObject
}
catch (SdkException<GetAnAudiobookError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnAudiobookError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AudiobookObject](Models/AudiobookObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnAudiobookError](Errors/GetAnAudiobookError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedChapterObject&gt; GetAudiobookChapters(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an audiobook's chapters. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audiobooks.GetAudiobookChapters(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedChapterObject
}
catch (SdkException<GetAudiobookChaptersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAudiobookChaptersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedChapterObject](Models/PagingSimplifiedChapterObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAudiobookChaptersError](Errors/GetAudiobookChaptersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyAudiobooks&gt; GetMultipleAudiobooks(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for several audiobooks identified by their Spotify IDs. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audiobooks.GetMultipleAudiobooks(ids, market);
    // TODO: Handle 'response' of type ManyAudiobooks
}
catch (SdkException<GetMultipleAudiobooksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetMultipleAudiobooksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyAudiobooks](Models/ManyAudiobooks.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetMultipleAudiobooksError](Errors/GetMultipleAudiobooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedAudiobookObject&gt; GetUsersSavedAudiobooks(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the audiobooks saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Audiobooks.GetUsersSavedAudiobooks();
    // TODO: Handle 'response' of type PagingSavedAudiobookObject
}
catch (SdkException<GetUsersSavedAudiobooksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedAudiobooksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedAudiobookObject](Models/PagingSavedAudiobookObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedAudiobooksError](Errors/GetUsersSavedAudiobooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAudiobooksUser(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more audiobooks from the Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Audiobooks.RemoveAudiobooksUser(ids);
}
catch (SdkException<RemoveAudiobooksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveAudiobooksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveAudiobooksUserError](Errors/RemoveAudiobooksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveAudiobooksUser(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more audiobooks to the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Audiobooks.SaveAudiobooksUser(ids);
}
catch (SdkException<SaveAudiobooksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveAudiobooksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveAudiobooksUserError](Errors/SaveAudiobooksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CategoriesApi

> Source: [CategoriesApi](Api/CategoriesApi.cs)

<details>
<summary><code>Task&lt;PagingFeaturedPlaylistObject&gt; GetACategoriesPlaylists(string categoryId, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of Spotify playlists tagged with a particular category.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CategoriesApi.GetACategoriesPlaylists(categoryId);
    // TODO: Handle 'response' of type PagingFeaturedPlaylistObject
}
catch (SdkException<GetACategoriesPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetACategoriesPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>categoryId</code> | <code>string</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingFeaturedPlaylistObject](Models/PagingFeaturedPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetACategoriesPlaylistsError](Errors/GetACategoriesPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CategoryObject&gt; GetACategory(string categoryId, string? locale, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a single category used to tag items in Spotify (on, for example, the Spotify player’s “Browse” tab).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CategoriesApi.GetACategory(categoryId, locale);
    // TODO: Handle 'response' of type CategoryObject
}
catch (SdkException<GetACategoryError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetACategoryError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>categoryId</code> | <code>string</code> | - |
| <code>locale</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CategoryObject](Models/CategoryObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetACategoryError](Errors/GetACategoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagedCategories&gt; GetCategories(string? locale, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of categories used to tag items in Spotify (on, for example, the Spotify player’s “Browse” tab).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CategoriesApi.GetCategories(locale);
    // TODO: Handle 'response' of type PagedCategories
}
catch (SdkException<GetCategoriesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCategoriesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>locale</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagedCategories](Models/PagedCategories.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCategoriesError](Errors/GetCategoriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Chapters

> Source: [Chapters](Api/Chapters.cs)

<details>
<summary><code>Task&lt;ChapterObject&gt; GetAChapter(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single audiobook chapter. Chapters are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Chapters.GetAChapter(id, market);
    // TODO: Handle 'response' of type ChapterObject
}
catch (SdkException<GetAChapterError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAChapterError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ChapterObject](Models/ChapterObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAChapterError](Errors/GetAChapterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedChapterObject&gt; GetAudiobookChapters(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an audiobook's chapters. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Chapters.GetAudiobookChapters(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedChapterObject
}
catch (SdkException<GetAudiobookChaptersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAudiobookChaptersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedChapterObject](Models/PagingSimplifiedChapterObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAudiobookChaptersError](Errors/GetAudiobookChaptersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyChapters&gt; GetSeveralChapters(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for several audiobook chapters identified by their Spotify IDs. Chapters are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Chapters.GetSeveralChapters(ids, market);
    // TODO: Handle 'response' of type ManyChapters
}
catch (SdkException<GetSeveralChaptersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetSeveralChaptersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyChapters](Models/ManyChapters.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetSeveralChaptersError](Errors/GetSeveralChaptersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Episodes

> Source: [Episodes](Api/Episodes.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedEpisodes(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more episodes is already saved in the current Spotify user's 'Your Episodes' library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer)..


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Episodes.CheckUsersSavedEpisodes(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedEpisodesError](Errors/CheckUsersSavedEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedEpisodeObject&gt; GetAShowsEpisodes(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an show’s episodes. Optional parameters can be used to limit the number of episodes returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Episodes.GetAShowsEpisodes(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedEpisodeObject
}
catch (SdkException<GetAShowsEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAShowsEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedEpisodeObject](Models/PagingSimplifiedEpisodeObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAShowsEpisodesError](Errors/GetAShowsEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EpisodeObject&gt; GetAnEpisode(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single episode identified by its
unique Spotify ID.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Episodes.GetAnEpisode(id, market);
    // TODO: Handle 'response' of type EpisodeObject
}
catch (SdkException<GetAnEpisodeError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnEpisodeError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EpisodeObject](Models/EpisodeObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnEpisodeError](Errors/GetAnEpisodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyEpisodes&gt; GetMultipleEpisodes(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for several episodes based on their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Episodes.GetMultipleEpisodes(ids, market);
    // TODO: Handle 'response' of type ManyEpisodes
}
catch (SdkException<GetMultipleEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetMultipleEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyEpisodes](Models/ManyEpisodes.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetMultipleEpisodesError](Errors/GetMultipleEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedEpisodeObject&gt; GetUsersSavedEpisodes(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the episodes saved in the current Spotify user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Episodes.GetUsersSavedEpisodes(market);
    // TODO: Handle 'response' of type PagingSavedEpisodeObject
}
catch (SdkException<GetUsersSavedEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedEpisodeObject](Models/PagingSavedEpisodeObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedEpisodesError](Errors/GetUsersSavedEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveEpisodesUser(string ids, RemoveEpisodesRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more episodes from the current user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Episodes.RemoveEpisodesUser(ids, body);
}
catch (SdkException<RemoveEpisodesUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveEpisodesUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveEpisodesRequest?](Models/RemoveEpisodesRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveEpisodesUserError](Errors/RemoveEpisodesUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveEpisodesUser(string ids, SaveEpisodesRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more episodes to the current user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Episodes.SaveEpisodesUser(ids, body);
}
catch (SdkException<SaveEpisodesUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveEpisodesUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveEpisodesRequest?](Models/SaveEpisodesRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveEpisodesUserError](Errors/SaveEpisodesUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Genres

> Source: [Genres](Api/Genres.cs)

<details>
<summary><code>Task&lt;ManyGenres&gt; GetRecommendationGenres(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of available genres seed parameter values for [recommendations](https://developer.spotify.com/documentation/web-api/reference/get-recommendations).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Genres.GetRecommendationGenres();
    // TODO: Handle 'response' of type ManyGenres
}
catch (SdkException<GetRecommendationGenresError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetRecommendationGenresError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyGenres](Models/ManyGenres.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetRecommendationGenresError](Errors/GetRecommendationGenresError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Library

> Source: [Library](Api/Library.cs)

<details>
<summary><code>Task ChangePlaylistDetails(string playlistId, PlaylistsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Change a playlist's name and public/private state. (The user must, of
course, own the playlist.)


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.ChangePlaylistDetails(playlistId, body);
}
catch (SdkException<ChangePlaylistDetailsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ChangePlaylistDetailsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsRequest?](Models/PlaylistsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ChangePlaylistDetailsError](Errors/ChangePlaylistDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckCurrentUserFollows(ItemType3 type, string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check to see if the current user is following one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckCurrentUserFollows(type, ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckCurrentUserFollowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckCurrentUserFollowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckCurrentUserFollowsError](Errors/CheckCurrentUserFollowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedAlbums(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more albums is already saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckUsersSavedAlbums(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedAlbumsError](Errors/CheckUsersSavedAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedAudiobooks(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more audiobooks are already saved in the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckUsersSavedAudiobooks(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedAudiobooksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedAudiobooksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedAudiobooksError](Errors/CheckUsersSavedAudiobooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedEpisodes(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more episodes is already saved in the current Spotify user's 'Your Episodes' library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer)..


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckUsersSavedEpisodes(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedEpisodesError](Errors/CheckUsersSavedEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedShows(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more shows is already saved in the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckUsersSavedShows(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedShowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedShowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedShowsError](Errors/CheckUsersSavedShowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedTracks(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more tracks is already saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CheckUsersSavedTracks(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedTracksError](Errors/CheckUsersSavedTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistObject&gt; CreatePlaylist(string userId, UsersPlaylistsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a playlist for a Spotify user. (The playlist will be empty until
you [add tracks](https://developer.spotify.com/documentation/web-api/reference/add-tracks-to-playlist).)
Each user is generally limited to a maximum of 11000 playlists.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.CreatePlaylist(userId, body);
    // TODO: Handle 'response' of type PlaylistObject
}
catch (SdkException<CreatePlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CreatePlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>userId</code> | <code>string</code> | - |
| <code>body</code> | <code>[UsersPlaylistsRequest?](Models/UsersPlaylistsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistObject](Models/PlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CreatePlaylistError](Errors/CreatePlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FollowArtistsUsers(ItemType2 type, string ids, FollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.FollowArtistsUsers(type, ids, body);
}
catch (SdkException<FollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type FollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType2](Models/Enums/ItemType2.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[FollowArtistsOrUsersRequest?](Models/FollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[FollowArtistsUsersError](Errors/FollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistObject&gt; GetAListOfCurrentUsersPlaylists(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the playlists owned or followed by the current Spotify
user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetAListOfCurrentUsersPlaylists();
    // TODO: Handle 'response' of type PagingPlaylistObject
}
catch (SdkException<GetAListOfCurrentUsersPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAListOfCurrentUsersPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistObject](Models/PagingPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAListOfCurrentUsersPlaylistsError](Errors/GetAListOfCurrentUsersPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorPagedArtists&gt; GetFollowed(ItemType1 type, string? after, int? limit = 20, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's followed artists.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetFollowed(type, after);
    // TODO: Handle 'response' of type CursorPagedArtists
}
catch (SdkException<GetFollowedError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetFollowedError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType1](Models/Enums/ItemType1.cs)</code> | - |
| <code>after</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorPagedArtists](Models/CursorPagedArtists.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetFollowedError](Errors/GetFollowedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedAlbumObject&gt; GetUsersSavedAlbums(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the albums saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersSavedAlbums(market);
    // TODO: Handle 'response' of type PagingSavedAlbumObject
}
catch (SdkException<GetUsersSavedAlbumsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedAlbumsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedAlbumObject](Models/PagingSavedAlbumObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedAlbumsError](Errors/GetUsersSavedAlbumsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedAudiobookObject&gt; GetUsersSavedAudiobooks(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the audiobooks saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersSavedAudiobooks();
    // TODO: Handle 'response' of type PagingSavedAudiobookObject
}
catch (SdkException<GetUsersSavedAudiobooksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedAudiobooksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedAudiobookObject](Models/PagingSavedAudiobookObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedAudiobooksError](Errors/GetUsersSavedAudiobooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedEpisodeObject&gt; GetUsersSavedEpisodes(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the episodes saved in the current Spotify user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersSavedEpisodes(market);
    // TODO: Handle 'response' of type PagingSavedEpisodeObject
}
catch (SdkException<GetUsersSavedEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedEpisodeObject](Models/PagingSavedEpisodeObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedEpisodesError](Errors/GetUsersSavedEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedShowObject&gt; GetUsersSavedShows(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of shows saved in the current Spotify user's library. Optional parameters can be used to limit the number of shows returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersSavedShows();
    // TODO: Handle 'response' of type PagingSavedShowObject
}
catch (SdkException<GetUsersSavedShowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedShowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedShowObject](Models/PagingSavedShowObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedShowsError](Errors/GetUsersSavedShowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedTrackObject&gt; GetUsersSavedTracks(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the songs saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersSavedTracks(market);
    // TODO: Handle 'response' of type PagingSavedTrackObject
}
catch (SdkException<GetUsersSavedTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedTrackObject](Models/PagingSavedTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedTracksError](Errors/GetUsersSavedTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingArtistObject&gt; GetUsersTopArtists(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top artists based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersTopArtists();
    // TODO: Handle 'response' of type PagingArtistObject
}
catch (SdkException<GetUsersTopArtistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopArtistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingArtistObject](Models/PagingArtistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopArtistsError](Errors/GetUsersTopArtistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingTrackObject&gt; GetUsersTopTracks(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top tracks based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Library.GetUsersTopTracks();
    // TODO: Handle 'response' of type PagingTrackObject
}
catch (SdkException<GetUsersTopTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingTrackObject](Models/PagingTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopTracksError](Errors/GetUsersTopTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAlbumsUser(string ids, RemoveAlbumsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more albums from the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.RemoveAlbumsUser(ids, body);
}
catch (SdkException<RemoveAlbumsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveAlbumsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveAlbumsRequest?](Models/RemoveAlbumsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveAlbumsUserError](Errors/RemoveAlbumsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveAudiobooksUser(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more audiobooks from the Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.RemoveAudiobooksUser(ids);
}
catch (SdkException<RemoveAudiobooksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveAudiobooksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveAudiobooksUserError](Errors/RemoveAudiobooksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveEpisodesUser(string ids, RemoveEpisodesRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more episodes from the current user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.RemoveEpisodesUser(ids, body);
}
catch (SdkException<RemoveEpisodesUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveEpisodesUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveEpisodesRequest?](Models/RemoveEpisodesRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveEpisodesUserError](Errors/RemoveEpisodesUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveShowsUser(string ids, string? market, RemoveShowsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete one or more shows from current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.RemoveShowsUser(ids, market, body);
}
catch (SdkException<RemoveShowsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveShowsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>body</code> | <code>[RemoveShowsRequest?](Models/RemoveShowsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveShowsUserError](Errors/RemoveShowsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTracksUser(string ids, RemoveTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more tracks from the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.RemoveTracksUser(ids, body);
}
catch (SdkException<RemoveTracksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveTracksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveTracksRequest?](Models/RemoveTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveTracksUserError](Errors/RemoveTracksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveAlbumsUser(string ids, SaveAlbumsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more albums to the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.SaveAlbumsUser(ids, body);
}
catch (SdkException<SaveAlbumsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveAlbumsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveAlbumsRequest?](Models/SaveAlbumsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveAlbumsUserError](Errors/SaveAlbumsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveAudiobooksUser(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more audiobooks to the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.SaveAudiobooksUser(ids);
}
catch (SdkException<SaveAudiobooksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveAudiobooksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveAudiobooksUserError](Errors/SaveAudiobooksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveEpisodesUser(string ids, SaveEpisodesRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more episodes to the current user's library.<br/>
This API endpoint is in __beta__ and could change without warning. Please share any feedback that you have, or issues that you discover, in our [developer community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.SaveEpisodesUser(ids, body);
}
catch (SdkException<SaveEpisodesUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveEpisodesUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveEpisodesRequest?](Models/SaveEpisodesRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveEpisodesUserError](Errors/SaveEpisodesUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveShowsUser(string ids, SaveShowsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more shows to current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.SaveShowsUser(ids, body);
}
catch (SdkException<SaveShowsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveShowsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveShowsRequest?](Models/SaveShowsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveShowsUserError](Errors/SaveShowsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveTracksUser(string ids, SaveTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more tracks to the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.SaveTracksUser(ids, body);
}
catch (SdkException<SaveTracksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveTracksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveTracksRequest?](Models/SaveTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveTracksUserError](Errors/SaveTracksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnfollowArtistsUsers(ItemType3 type, string ids, UnfollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Library.UnfollowArtistsUsers(type, ids, body);
}
catch (SdkException<UnfollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UnfollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[UnfollowArtistsOrUsersRequest?](Models/UnfollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UnfollowArtistsUsersError](Errors/UnfollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MarketsApi

> Source: [MarketsApi](Api/MarketsApi.cs)

<details>
<summary><code>Task&lt;Markets&gt; GetAvailableMarkets(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the list of markets where Spotify is available.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketsApi.GetAvailableMarkets();
    // TODO: Handle 'response' of type Markets
}
catch (SdkException<GetAvailableMarketsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAvailableMarketsError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Markets](Models/Markets.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAvailableMarketsError](Errors/GetAvailableMarketsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Player

> Source: [Player](Api/Player.cs)

<details>
<summary><code>Task AddToQueue(string uri, string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add an item to the end of the user's current playback queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.AddToQueue(uri, deviceId);
}
catch (SdkException<AddToQueueError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type AddToQueueError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>uri</code> | <code>string</code> | - |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[AddToQueueError](Errors/AddToQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyDevices&gt; GetAUsersAvailableDevices(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information about a user’s available Spotify Connect devices. Some device models are not supported and will not be listed in the API response.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Player.GetAUsersAvailableDevices();
    // TODO: Handle 'response' of type ManyDevices
}
catch (SdkException<GetAUsersAvailableDevicesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAUsersAvailableDevicesError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyDevices](Models/ManyDevices.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAUsersAvailableDevicesError](Errors/GetAUsersAvailableDevicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CurrentlyPlayingContextObject&gt; GetInformationAboutTheUsersCurrentPlayback(string? market, string? additionalTypes, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information about the user’s current playback state, including track or episode, progress, and active device.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Player.GetInformationAboutTheUsersCurrentPlayback(market, additionalTypes);
    // TODO: Handle 'response' of type CurrentlyPlayingContextObject
}
catch (SdkException<GetInformationAboutTheUsersCurrentPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetInformationAboutTheUsersCurrentPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>additionalTypes</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CurrentlyPlayingContextObject](Models/CurrentlyPlayingContextObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetInformationAboutTheUsersCurrentPlaybackError](Errors/GetInformationAboutTheUsersCurrentPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;QueueObject&gt; GetQueue(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the list of objects that make up the user's queue.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Player.GetQueue();
    // TODO: Handle 'response' of type QueueObject
}
catch (SdkException<GetQueueError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetQueueError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[QueueObject](Models/QueueObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetQueueError](Errors/GetQueueError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorPagingPlayHistoryObject&gt; GetRecentlyPlayed(long? after, int? before, int? limit = 20, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get tracks from the current user's recently played tracks.
_**Note**: Currently doesn't support podcast episodes._


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Player.GetRecentlyPlayed(after, before);
    // TODO: Handle 'response' of type CursorPagingPlayHistoryObject
}
catch (SdkException<GetRecentlyPlayedError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetRecentlyPlayedError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>after</code> | <code>long?</code> | - |
| <code>before</code> | <code>int?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorPagingPlayHistoryObject](Models/CursorPagingPlayHistoryObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetRecentlyPlayedError](Errors/GetRecentlyPlayedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CurrentlyPlayingObject&gt; GetTheUsersCurrentlyPlayingTrack(string? market, string? additionalTypes, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the object currently being played on the user's Spotify account.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Player.GetTheUsersCurrentlyPlayingTrack(market, additionalTypes);
    // TODO: Handle 'response' of type CurrentlyPlayingObject
}
catch (SdkException<GetTheUsersCurrentlyPlayingTrackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetTheUsersCurrentlyPlayingTrackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>additionalTypes</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CurrentlyPlayingObject](Models/CurrentlyPlayingObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetTheUsersCurrentlyPlayingTrackError](Errors/GetTheUsersCurrentlyPlayingTrackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PauseAUsersPlayback(string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pause playback on the user's account. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.PauseAUsersPlayback(deviceId);
}
catch (SdkException<PauseAUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type PauseAUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[PauseAUsersPlaybackError](Errors/PauseAUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SeekToPositionInCurrentlyPlayingTrack(int positionMs, string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Seeks to the given position in the user’s currently playing track. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.SeekToPositionInCurrentlyPlayingTrack(positionMs, deviceId);
}
catch (SdkException<SeekToPositionInCurrentlyPlayingTrackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SeekToPositionInCurrentlyPlayingTrackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>positionMs</code> | <code>int</code> | - |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SeekToPositionInCurrentlyPlayingTrackError](Errors/SeekToPositionInCurrentlyPlayingTrackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetRepeatModeOnUsersPlayback(string state, string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set the repeat mode for the user's playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.SetRepeatModeOnUsersPlayback(state, deviceId);
}
catch (SdkException<SetRepeatModeOnUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SetRepeatModeOnUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>state</code> | <code>string</code> | - |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SetRepeatModeOnUsersPlaybackError](Errors/SetRepeatModeOnUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetVolumeForUsersPlayback(int volumePercent, string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set the volume for the user’s current playback device. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.SetVolumeForUsersPlayback(volumePercent, deviceId);
}
catch (SdkException<SetVolumeForUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SetVolumeForUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>volumePercent</code> | <code>int</code> | - |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SetVolumeForUsersPlaybackError](Errors/SetVolumeForUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SkipUsersPlaybackToNextTrack(string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Skips to next track in the user’s queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.SkipUsersPlaybackToNextTrack(deviceId);
}
catch (SdkException<SkipUsersPlaybackToNextTrackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SkipUsersPlaybackToNextTrackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SkipUsersPlaybackToNextTrackError](Errors/SkipUsersPlaybackToNextTrackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SkipUsersPlaybackToPreviousTrack(string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Skips to previous track in the user’s queue. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.SkipUsersPlaybackToPreviousTrack(deviceId);
}
catch (SdkException<SkipUsersPlaybackToPreviousTrackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SkipUsersPlaybackToPreviousTrackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SkipUsersPlaybackToPreviousTrackError](Errors/SkipUsersPlaybackToPreviousTrackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartAUsersPlayback(string? deviceId, StartOrResumePlaybackRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start a new context or resume current playback on the user's active device. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.StartAUsersPlayback(deviceId, body);
}
catch (SdkException<StartAUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type StartAUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>deviceId</code> | <code>string?</code> | - |
| <code>body</code> | <code>[StartOrResumePlaybackRequest?](Models/StartOrResumePlaybackRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[StartAUsersPlaybackError](Errors/StartAUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ToggleShuffleForUsersPlayback(bool state, string? deviceId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Toggle shuffle on or off for user’s playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.ToggleShuffleForUsersPlayback(state, deviceId);
}
catch (SdkException<ToggleShuffleForUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ToggleShuffleForUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>state</code> | <code>bool</code> | - |
| <code>deviceId</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ToggleShuffleForUsersPlaybackError](Errors/ToggleShuffleForUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TransferAUsersPlayback(MePlayerRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Transfer playback to a new device and optionally begin playback. This API only works for users who have Spotify Premium. The order of execution is not guaranteed when you use this API with other Player API endpoints.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Player.TransferAUsersPlayback(body);
}
catch (SdkException<TransferAUsersPlaybackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type TransferAUsersPlaybackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>body</code> | <code>[MePlayerRequest?](Models/MePlayerRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[TransferAUsersPlaybackError](Errors/TransferAUsersPlaybackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Playlists

> Source: [Playlists](Api/Playlists.cs)

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; AddTracksToPlaylist(string playlistId, int? position, string? uris, PlaylistsTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add one or more items to a user's playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.AddTracksToPlaylist(playlistId, position, uris, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<AddTracksToPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type AddTracksToPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>position</code> | <code>int?</code> | - |
| <code>uris</code> | <code>string?</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest?](Models/PlaylistsTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[AddTracksToPlaylistError](Errors/AddTracksToPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ChangePlaylistDetails(string playlistId, PlaylistsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Change a playlist's name and public/private state. (The user must, of
course, own the playlist.)


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Playlists.ChangePlaylistDetails(playlistId, body);
}
catch (SdkException<ChangePlaylistDetailsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ChangePlaylistDetailsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsRequest?](Models/PlaylistsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ChangePlaylistDetailsError](Errors/ChangePlaylistDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckIfUserFollowsPlaylist(string playlistId, string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check to see if one or more Spotify users are following a specified playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.CheckIfUserFollowsPlaylist(playlistId, ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckIfUserFollowsPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckIfUserFollowsPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckIfUserFollowsPlaylistError](Errors/CheckIfUserFollowsPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistObject&gt; CreatePlaylist(string userId, UsersPlaylistsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a playlist for a Spotify user. (The playlist will be empty until
you [add tracks](https://developer.spotify.com/documentation/web-api/reference/add-tracks-to-playlist).)
Each user is generally limited to a maximum of 11000 playlists.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.CreatePlaylist(userId, body);
    // TODO: Handle 'response' of type PlaylistObject
}
catch (SdkException<CreatePlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CreatePlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>userId</code> | <code>string</code> | - |
| <code>body</code> | <code>[UsersPlaylistsRequest?](Models/UsersPlaylistsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistObject](Models/PlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CreatePlaylistError](Errors/CreatePlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FollowPlaylist(string playlistId, PlaylistsFollowersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add the current user as a follower of a playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Playlists.FollowPlaylist(playlistId, body);
}
catch (SdkException<FollowPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type FollowPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsFollowersRequest?](Models/PlaylistsFollowersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[FollowPlaylistError](Errors/FollowPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingFeaturedPlaylistObject&gt; GetACategoriesPlaylists(string categoryId, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of Spotify playlists tagged with a particular category.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetACategoriesPlaylists(categoryId);
    // TODO: Handle 'response' of type PagingFeaturedPlaylistObject
}
catch (SdkException<GetACategoriesPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetACategoriesPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>categoryId</code> | <code>string</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingFeaturedPlaylistObject](Models/PagingFeaturedPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetACategoriesPlaylistsError](Errors/GetACategoriesPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistObject&gt; GetAListOfCurrentUsersPlaylists(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the playlists owned or followed by the current Spotify
user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetAListOfCurrentUsersPlaylists();
    // TODO: Handle 'response' of type PagingPlaylistObject
}
catch (SdkException<GetAListOfCurrentUsersPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAListOfCurrentUsersPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistObject](Models/PagingPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAListOfCurrentUsersPlaylistsError](Errors/GetAListOfCurrentUsersPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingFeaturedPlaylistObject&gt; GetFeaturedPlaylists(string? locale, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of Spotify featured playlists (shown, for example, on a Spotify player's 'Browse' tab).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetFeaturedPlaylists(locale);
    // TODO: Handle 'response' of type PagingFeaturedPlaylistObject
}
catch (SdkException<GetFeaturedPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetFeaturedPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>locale</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingFeaturedPlaylistObject](Models/PagingFeaturedPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetFeaturedPlaylistsError](Errors/GetFeaturedPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistObject&gt; GetListUsersPlaylists(string userId, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the playlists owned or followed by a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetListUsersPlaylists(userId);
    // TODO: Handle 'response' of type PagingPlaylistObject
}
catch (SdkException<GetListUsersPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetListUsersPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>userId</code> | <code>string</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistObject](Models/PagingPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetListUsersPlaylistsError](Errors/GetListUsersPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistObject&gt; GetPlaylist(string playlistId, string? market, string? fields, string? additionalTypes, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a playlist owned by a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetPlaylist(playlistId, market, fields, additionalTypes);
    // TODO: Handle 'response' of type PlaylistObject
}
catch (SdkException<GetPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>fields</code> | <code>string?</code> | - |
| <code>additionalTypes</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistObject](Models/PlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetPlaylistError](Errors/GetPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ImageObject&gt;&gt; GetPlaylistCover(string playlistId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current image associated with a specific playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetPlaylistCover(playlistId);
    // TODO: Handle 'response' of type IReadOnlyList<ImageObject>
}
catch (SdkException<GetPlaylistCoverError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetPlaylistCoverError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ImageObject](Models/ImageObject.cs)&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetPlaylistCoverError](Errors/GetPlaylistCoverError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistTrackObject&gt; GetPlaylistsTracks(string playlistId, string? market, string? fields, string? additionalTypes, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get full details of the items of a playlist owned by a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.GetPlaylistsTracks(playlistId, market, fields, additionalTypes);
    // TODO: Handle 'response' of type PagingPlaylistTrackObject
}
catch (SdkException<GetPlaylistsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetPlaylistsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>fields</code> | <code>string?</code> | - |
| <code>additionalTypes</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistTrackObject](Models/PagingPlaylistTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetPlaylistsTracksError](Errors/GetPlaylistsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; RemoveTracksPlaylist(string playlistId, PlaylistsTracksRequest2? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more items from a user's playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.RemoveTracksPlaylist(playlistId, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<RemoveTracksPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveTracksPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest2?](Models/PlaylistsTracksRequest2.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveTracksPlaylistError](Errors/RemoveTracksPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; ReorderOrReplacePlaylistsTracks(string playlistId, string? uris, PlaylistsTracksRequest1? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Either reorder or replace items in a playlist depending on the request's parameters.
To reorder items, include `range_start`, `insert_before`, `range_length` and `snapshot_id` in the request's body.
To replace items, include `uris` as either a query parameter or in the request's body.
Replacing items in a playlist will overwrite its existing items. This operation can be used for replacing or clearing items in a playlist.
<br/>
**Note**: Replace and reorder are mutually exclusive operations which share the same endpoint, but have different parameters.
These operations can't be applied together in a single request.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Playlists.ReorderOrReplacePlaylistsTracks(playlistId, uris, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<ReorderOrReplacePlaylistsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ReorderOrReplacePlaylistsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>uris</code> | <code>string?</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest1?](Models/PlaylistsTracksRequest1.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ReorderOrReplacePlaylistsTracksError](Errors/ReorderOrReplacePlaylistsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnfollowPlaylist(string playlistId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the current user as a follower of a playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Playlists.UnfollowPlaylist(playlistId);
}
catch (SdkException<UnfollowPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UnfollowPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UnfollowPlaylistError](Errors/UnfollowPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UploadCustomPlaylistCover(string playlistId, object body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replace the image used to represent a specific playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Playlists.UploadCustomPlaylistCover(playlistId, body);
}
catch (SdkException<UploadCustomPlaylistCoverError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UploadCustomPlaylistCoverError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>object</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UploadCustomPlaylistCoverError](Errors/UploadCustomPlaylistCoverError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](Api/Search.cs)

<details>
<summary><code>Task&lt;SearchItems&gt; SearchInvoke(string q, IReadOnlyList&lt;Itemtype&gt; type, string? market, IncludeExternal? includeExternal, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about albums, artists, playlists, tracks, shows, episodes or audiobooks
that match a keyword string. Audiobooks are only available within the US, UK, Canada, Ireland, New Zealand and Australia markets.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchInvoke(q, type, market, includeExternal);
    // TODO: Handle 'response' of type SearchItems
}
catch (SdkException<SearchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SearchError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>q</code> | <code>string</code> | - |
| <code>type</code> | <code>IReadOnlyList&lt;[Itemtype](Models/Enums/Itemtype.cs)&gt;</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>includeExternal</code> | <code>[IncludeExternal?](Models/Enums/IncludeExternal.cs)</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchItems](Models/SearchItems.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SearchError](Errors/SearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Shows

> Source: [Shows](Api/Shows.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedShows(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more shows is already saved in the current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shows.CheckUsersSavedShows(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedShowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedShowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedShowsError](Errors/CheckUsersSavedShowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ShowObject&gt; GetAShow(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single show identified by its
unique Spotify ID.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shows.GetAShow(id, market);
    // TODO: Handle 'response' of type ShowObject
}
catch (SdkException<GetAShowError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAShowError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ShowObject](Models/ShowObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAShowError](Errors/GetAShowError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedEpisodeObject&gt; GetAShowsEpisodes(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an show’s episodes. Optional parameters can be used to limit the number of episodes returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shows.GetAShowsEpisodes(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedEpisodeObject
}
catch (SdkException<GetAShowsEpisodesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAShowsEpisodesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedEpisodeObject](Models/PagingSimplifiedEpisodeObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAShowsEpisodesError](Errors/GetAShowsEpisodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManySimplifiedShows&gt; GetMultipleShows(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for several shows based on their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shows.GetMultipleShows(ids, market);
    // TODO: Handle 'response' of type ManySimplifiedShows
}
catch (SdkException<GetMultipleShowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetMultipleShowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManySimplifiedShows](Models/ManySimplifiedShows.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetMultipleShowsError](Errors/GetMultipleShowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedShowObject&gt; GetUsersSavedShows(int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of shows saved in the current Spotify user's library. Optional parameters can be used to limit the number of shows returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Shows.GetUsersSavedShows();
    // TODO: Handle 'response' of type PagingSavedShowObject
}
catch (SdkException<GetUsersSavedShowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedShowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedShowObject](Models/PagingSavedShowObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedShowsError](Errors/GetUsersSavedShowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveShowsUser(string ids, string? market, RemoveShowsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete one or more shows from current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Shows.RemoveShowsUser(ids, market, body);
}
catch (SdkException<RemoveShowsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveShowsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>body</code> | <code>[RemoveShowsRequest?](Models/RemoveShowsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveShowsUserError](Errors/RemoveShowsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveShowsUser(string ids, SaveShowsRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more shows to current Spotify user's library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Shows.SaveShowsUser(ids, body);
}
catch (SdkException<SaveShowsUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveShowsUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveShowsRequest?](Models/SaveShowsRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveShowsUserError](Errors/SaveShowsUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tracks

> Source: [Tracks](Api/Tracks.cs)

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; AddTracksToPlaylist(string playlistId, int? position, string? uris, PlaylistsTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add one or more items to a user's playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.AddTracksToPlaylist(playlistId, position, uris, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<AddTracksToPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type AddTracksToPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>position</code> | <code>int?</code> | - |
| <code>uris</code> | <code>string?</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest?](Models/PlaylistsTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[AddTracksToPlaylistError](Errors/AddTracksToPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckUsersSavedTracks(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check if one or more tracks is already saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.CheckUsersSavedTracks(ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckUsersSavedTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckUsersSavedTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckUsersSavedTracksError](Errors/CheckUsersSavedTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSimplifiedTrackObject&gt; GetAnAlbumsTracks(string id, string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an album’s tracks.
Optional parameters can be used to limit the number of tracks returned.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetAnAlbumsTracks(id, market);
    // TODO: Handle 'response' of type PagingSimplifiedTrackObject
}
catch (SdkException<GetAnAlbumsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnAlbumsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSimplifiedTrackObject](Models/PagingSimplifiedTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnAlbumsTracksError](Errors/GetAnAlbumsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyTracks&gt; GetAnArtistsTopTracks(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information about an artist's top tracks by country.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetAnArtistsTopTracks(id, market);
    // TODO: Handle 'response' of type ManyTracks
}
catch (SdkException<GetAnArtistsTopTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAnArtistsTopTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyTracks](Models/ManyTracks.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAnArtistsTopTracksError](Errors/GetAnArtistsTopTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AudioAnalysisObject&gt; GetAudioAnalysis(string id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a low-level audio analysis for a track in the Spotify catalog. The audio analysis describes the track’s structure and musical content, including rhythm, pitch, and timbre.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetAudioAnalysis(id);
    // TODO: Handle 'response' of type AudioAnalysisObject
}
catch (SdkException<GetAudioAnalysisError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAudioAnalysisError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AudioAnalysisObject](Models/AudioAnalysisObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAudioAnalysisError](Errors/GetAudioAnalysisError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AudioFeaturesObject&gt; GetAudioFeatures(string id, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get audio feature information for a single track identified by its unique
Spotify ID.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetAudioFeatures(id);
    // TODO: Handle 'response' of type AudioFeaturesObject
}
catch (SdkException<GetAudioFeaturesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetAudioFeaturesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AudioFeaturesObject](Models/AudioFeaturesObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetAudioFeaturesError](Errors/GetAudioFeaturesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistTrackObject&gt; GetPlaylistsTracks(string playlistId, string? market, string? fields, string? additionalTypes, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get full details of the items of a playlist owned by a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetPlaylistsTracks(playlistId, market, fields, additionalTypes);
    // TODO: Handle 'response' of type PagingPlaylistTrackObject
}
catch (SdkException<GetPlaylistsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetPlaylistsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |
| <code>fields</code> | <code>string?</code> | - |
| <code>additionalTypes</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistTrackObject](Models/PagingPlaylistTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetPlaylistsTracksError](Errors/GetPlaylistsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RecommendationsObject&gt; GetRecommendations(string? market, string? seedArtists, string? seedGenres, string? seedTracks, double? minAcousticness, double? maxAcousticness, double? targetAcousticness, double? minDanceability, double? maxDanceability, double? targetDanceability, int? minDurationMs, int? maxDurationMs, int? targetDurationMs, double? minEnergy, double? maxEnergy, double? targetEnergy, double? minInstrumentalness, double? maxInstrumentalness, double? targetInstrumentalness, int? minKey, int? maxKey, int? targetKey, double? minLiveness, double? maxLiveness, double? targetLiveness, double? minLoudness, double? maxLoudness, double? targetLoudness, int? minMode, int? maxMode, int? targetMode, int? minPopularity, int? maxPopularity, int? targetPopularity, double? minSpeechiness, double? maxSpeechiness, double? targetSpeechiness, double? minTempo, double? maxTempo, double? targetTempo, int? minTimeSignature, int? maxTimeSignature, int? targetTimeSignature, double? minValence, double? maxValence, double? targetValence, int? limit = 20, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Recommendations are generated based on the available information for a given seed entity and matched against similar artists and tracks. If there is sufficient information about the provided seeds, a list of tracks will be returned together with pool size details.

For artists and tracks that are very new or obscure there might not be enough data to generate a list of tracks.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetRecommendations(market,
        seedArtists,
        seedGenres,
        seedTracks,
        minAcousticness,
        maxAcousticness,
        targetAcousticness,
        minDanceability,
        maxDanceability,
        targetDanceability,
        minDurationMs,
        maxDurationMs,
        targetDurationMs,
        minEnergy,
        maxEnergy,
        targetEnergy,
        minInstrumentalness,
        maxInstrumentalness,
        targetInstrumentalness,
        minKey,
        maxKey,
        targetKey,
        minLiveness,
        maxLiveness,
        targetLiveness,
        minLoudness,
        maxLoudness,
        targetLoudness,
        minMode,
        maxMode,
        targetMode,
        minPopularity,
        maxPopularity,
        targetPopularity,
        minSpeechiness,
        maxSpeechiness,
        targetSpeechiness,
        minTempo,
        maxTempo,
        targetTempo,
        minTimeSignature,
        maxTimeSignature,
        targetTimeSignature,
        minValence,
        maxValence,
        targetValence);
    // TODO: Handle 'response' of type RecommendationsObject
}
catch (SdkException<GetRecommendationsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetRecommendationsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>seedArtists</code> | <code>string?</code> | - |
| <code>seedGenres</code> | <code>string?</code> | - |
| <code>seedTracks</code> | <code>string?</code> | - |
| <code>minAcousticness</code> | <code>double?</code> | - |
| <code>maxAcousticness</code> | <code>double?</code> | - |
| <code>targetAcousticness</code> | <code>double?</code> | - |
| <code>minDanceability</code> | <code>double?</code> | - |
| <code>maxDanceability</code> | <code>double?</code> | - |
| <code>targetDanceability</code> | <code>double?</code> | - |
| <code>minDurationMs</code> | <code>int?</code> | - |
| <code>maxDurationMs</code> | <code>int?</code> | - |
| <code>targetDurationMs</code> | <code>int?</code> | - |
| <code>minEnergy</code> | <code>double?</code> | - |
| <code>maxEnergy</code> | <code>double?</code> | - |
| <code>targetEnergy</code> | <code>double?</code> | - |
| <code>minInstrumentalness</code> | <code>double?</code> | - |
| <code>maxInstrumentalness</code> | <code>double?</code> | - |
| <code>targetInstrumentalness</code> | <code>double?</code> | - |
| <code>minKey</code> | <code>int?</code> | - |
| <code>maxKey</code> | <code>int?</code> | - |
| <code>targetKey</code> | <code>int?</code> | - |
| <code>minLiveness</code> | <code>double?</code> | - |
| <code>maxLiveness</code> | <code>double?</code> | - |
| <code>targetLiveness</code> | <code>double?</code> | - |
| <code>minLoudness</code> | <code>double?</code> | - |
| <code>maxLoudness</code> | <code>double?</code> | - |
| <code>targetLoudness</code> | <code>double?</code> | - |
| <code>minMode</code> | <code>int?</code> | - |
| <code>maxMode</code> | <code>int?</code> | - |
| <code>targetMode</code> | <code>int?</code> | - |
| <code>minPopularity</code> | <code>int?</code> | - |
| <code>maxPopularity</code> | <code>int?</code> | - |
| <code>targetPopularity</code> | <code>int?</code> | - |
| <code>minSpeechiness</code> | <code>double?</code> | - |
| <code>maxSpeechiness</code> | <code>double?</code> | - |
| <code>targetSpeechiness</code> | <code>double?</code> | - |
| <code>minTempo</code> | <code>double?</code> | - |
| <code>maxTempo</code> | <code>double?</code> | - |
| <code>targetTempo</code> | <code>double?</code> | - |
| <code>minTimeSignature</code> | <code>int?</code> | - |
| <code>maxTimeSignature</code> | <code>int?</code> | - |
| <code>targetTimeSignature</code> | <code>int?</code> | - |
| <code>minValence</code> | <code>double?</code> | - |
| <code>maxValence</code> | <code>double?</code> | - |
| <code>targetValence</code> | <code>double?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RecommendationsObject](Models/RecommendationsObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetRecommendationsError](Errors/GetRecommendationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyAudioFeatures&gt; GetSeveralAudioFeatures(string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get audio features for multiple tracks based on their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetSeveralAudioFeatures(ids);
    // TODO: Handle 'response' of type ManyAudioFeatures
}
catch (SdkException<GetSeveralAudioFeaturesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetSeveralAudioFeaturesError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyAudioFeatures](Models/ManyAudioFeatures.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetSeveralAudioFeaturesError](Errors/GetSeveralAudioFeaturesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ManyTracks&gt; GetSeveralTracks(string ids, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for multiple tracks based on their Spotify IDs.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetSeveralTracks(ids, market);
    // TODO: Handle 'response' of type ManyTracks
}
catch (SdkException<GetSeveralTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetSeveralTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ManyTracks](Models/ManyTracks.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetSeveralTracksError](Errors/GetSeveralTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TrackObject&gt; GetTrack(string id, string? market, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Spotify catalog information for a single track identified by its
unique Spotify ID.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetTrack(id, market);
    // TODO: Handle 'response' of type TrackObject
}
catch (SdkException<GetTrackError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetTrackError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>id</code> | <code>string</code> | - |
| <code>market</code> | <code>string?</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TrackObject](Models/TrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetTrackError](Errors/GetTrackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingSavedTrackObject&gt; GetUsersSavedTracks(string? market, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the songs saved in the current Spotify user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetUsersSavedTracks(market);
    // TODO: Handle 'response' of type PagingSavedTrackObject
}
catch (SdkException<GetUsersSavedTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersSavedTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>market</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingSavedTrackObject](Models/PagingSavedTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersSavedTracksError](Errors/GetUsersSavedTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingTrackObject&gt; GetUsersTopTracks(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top tracks based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.GetUsersTopTracks();
    // TODO: Handle 'response' of type PagingTrackObject
}
catch (SdkException<GetUsersTopTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingTrackObject](Models/PagingTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopTracksError](Errors/GetUsersTopTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; RemoveTracksPlaylist(string playlistId, PlaylistsTracksRequest2? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more items from a user's playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.RemoveTracksPlaylist(playlistId, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<RemoveTracksPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveTracksPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest2?](Models/PlaylistsTracksRequest2.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveTracksPlaylistError](Errors/RemoveTracksPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTracksUser(string ids, RemoveTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove one or more tracks from the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tracks.RemoveTracksUser(ids, body);
}
catch (SdkException<RemoveTracksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type RemoveTracksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[RemoveTracksRequest?](Models/RemoveTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[RemoveTracksUserError](Errors/RemoveTracksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PlaylistSnapshotId&gt; ReorderOrReplacePlaylistsTracks(string playlistId, string? uris, PlaylistsTracksRequest1? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Either reorder or replace items in a playlist depending on the request's parameters.
To reorder items, include `range_start`, `insert_before`, `range_length` and `snapshot_id` in the request's body.
To replace items, include `uris` as either a query parameter or in the request's body.
Replacing items in a playlist will overwrite its existing items. This operation can be used for replacing or clearing items in a playlist.
<br/>
**Note**: Replace and reorder are mutually exclusive operations which share the same endpoint, but have different parameters.
These operations can't be applied together in a single request.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tracks.ReorderOrReplacePlaylistsTracks(playlistId, uris, body);
    // TODO: Handle 'response' of type PlaylistSnapshotId
}
catch (SdkException<ReorderOrReplacePlaylistsTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type ReorderOrReplacePlaylistsTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>uris</code> | <code>string?</code> | - |
| <code>body</code> | <code>[PlaylistsTracksRequest1?](Models/PlaylistsTracksRequest1.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PlaylistSnapshotId](Models/PlaylistSnapshotId.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[ReorderOrReplacePlaylistsTracksError](Errors/ReorderOrReplacePlaylistsTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SaveTracksUser(string ids, SaveTracksRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Save one or more tracks to the current user's 'Your Music' library.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tracks.SaveTracksUser(ids, body);
}
catch (SdkException<SaveTracksUserError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type SaveTracksUserError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[SaveTracksRequest?](Models/SaveTracksRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[SaveTracksUserError](Errors/SaveTracksUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](Api/Users.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckCurrentUserFollows(ItemType3 type, string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check to see if the current user is following one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.CheckCurrentUserFollows(type, ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckCurrentUserFollowsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckCurrentUserFollowsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckCurrentUserFollowsError](Errors/CheckCurrentUserFollowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;bool&gt;&gt; CheckIfUserFollowsPlaylist(string playlistId, string ids, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check to see if one or more Spotify users are following a specified playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.CheckIfUserFollowsPlaylist(playlistId, ids);
    // TODO: Handle 'response' of type IReadOnlyList<bool>
}
catch (SdkException<CheckIfUserFollowsPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type CheckIfUserFollowsPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>ids</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;bool&gt;</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[CheckIfUserFollowsPlaylistError](Errors/CheckIfUserFollowsPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FollowArtistsUsers(ItemType2 type, string ids, FollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.FollowArtistsUsers(type, ids, body);
}
catch (SdkException<FollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type FollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType2](Models/Enums/ItemType2.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[FollowArtistsOrUsersRequest?](Models/FollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[FollowArtistsUsersError](Errors/FollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FollowPlaylist(string playlistId, PlaylistsFollowersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add the current user as a follower of a playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.FollowPlaylist(playlistId, body);
}
catch (SdkException<FollowPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type FollowPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |
| <code>body</code> | <code>[PlaylistsFollowersRequest?](Models/PlaylistsFollowersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[FollowPlaylistError](Errors/FollowPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PrivateUserObject&gt; GetCurrentUsersProfile(RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get detailed profile information about the current user (including the
current user's username).


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetCurrentUsersProfile();
    // TODO: Handle 'response' of type PrivateUserObject
}
catch (SdkException<GetCurrentUsersProfileError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetCurrentUsersProfileError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PrivateUserObject](Models/PrivateUserObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetCurrentUsersProfileError](Errors/GetCurrentUsersProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CursorPagedArtists&gt; GetFollowed(ItemType1 type, string? after, int? limit = 20, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's followed artists.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetFollowed(type, after);
    // TODO: Handle 'response' of type CursorPagedArtists
}
catch (SdkException<GetFollowedError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetFollowedError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType1](Models/Enums/ItemType1.cs)</code> | - |
| <code>after</code> | <code>string?</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CursorPagedArtists](Models/CursorPagedArtists.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetFollowedError](Errors/GetFollowedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingPlaylistObject&gt; GetListUsersPlaylists(string userId, int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the playlists owned or followed by a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetListUsersPlaylists(userId);
    // TODO: Handle 'response' of type PagingPlaylistObject
}
catch (SdkException<GetListUsersPlaylistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetListUsersPlaylistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>userId</code> | <code>string</code> | - |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingPlaylistObject](Models/PagingPlaylistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetListUsersPlaylistsError](Errors/GetListUsersPlaylistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PublicUserObject&gt; GetUsersProfile(string userId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get public profile information about a Spotify user.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUsersProfile(userId);
    // TODO: Handle 'response' of type PublicUserObject
}
catch (SdkException<GetUsersProfileError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersProfileError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>userId</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PublicUserObject](Models/PublicUserObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersProfileError](Errors/GetUsersProfileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingArtistObject&gt; GetUsersTopArtists(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top artists based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUsersTopArtists();
    // TODO: Handle 'response' of type PagingArtistObject
}
catch (SdkException<GetUsersTopArtistsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopArtistsError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingArtistObject](Models/PagingArtistObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopArtistsError](Errors/GetUsersTopArtistsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PagingTrackObject&gt; GetUsersTopTracks(string? timeRange = "medium_term", int? limit = 20, int? offset = 0, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the current user's top tracks based on calculated affinity.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.GetUsersTopTracks();
    // TODO: Handle 'response' of type PagingTrackObject
}
catch (SdkException<GetUsersTopTracksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type GetUsersTopTracksError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>timeRange</code> | <code>string?</code> | **Default**: "medium_term" |
| <code>limit</code> | <code>int?</code> | **Default**: 20 |
| <code>offset</code> | <code>int?</code> | **Default**: 0 |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PagingTrackObject](Models/PagingTrackObject.cs)</code>

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[GetUsersTopTracksError](Errors/GetUsersTopTracksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnfollowArtistsUsers(ItemType3 type, string ids, UnfollowArtistsOrUsersRequest? body, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the current user as a follower of one or more artists or other Spotify users.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.UnfollowArtistsUsers(type, ids, body);
}
catch (SdkException<UnfollowArtistsUsersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UnfollowArtistsUsersError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>type</code> | <code>[ItemType3](Models/Enums/ItemType3.cs)</code> | - |
| <code>ids</code> | <code>string</code> | - |
| <code>body</code> | <code>[UnfollowArtistsOrUsersRequest?](Models/UnfollowArtistsOrUsersRequest.cs)</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UnfollowArtistsUsersError](Errors/UnfollowArtistsUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnfollowPlaylist(string playlistId, RequestOptions? requestOptions = null, CancellationToken ct = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the current user as a follower of a playlist.


</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Users.UnfollowPlaylist(playlistId);
}
catch (SdkException<UnfollowPlaylistError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type UnfollowPlaylistError
    }
}
```

</dd>
</dl>

### Parameters

<dl>
<dd>

| Name | Type | Description |
| --- | --- | --- |
| <code>playlistId</code> | <code>string</code> | - |

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[SdkException](Core/Exceptions/SdkException.cs)&lt;[UnfollowPlaylistError](Errors/UnfollowPlaylistError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

