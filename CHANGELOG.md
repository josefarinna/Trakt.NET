# Changelog

All notable changes to Trakt.NET are documented in this file. Changes for 1.x and older versions are in [Changelogs/CHANGELOG-v1.md](Changelogs/CHANGELOG-v1.md).

## [2.3.0] - Unreleased

### New Features & API Endpoints

- **Awards API (`client.Awards`, `client.Movies`, `client.Shows`, `client.People`)**
  - Added support for award catalog, award ceremonies, and movie, show, and person awards.

- **Anticipated Recommendations (`client.Movies`, `client.Shows`, `client.Media`, `client.Recommendations`)**
  - Added support for personalized anticipated recommendations for movies, shows, and media.

- **Smart List Award Filters (`client.SmartLists`)**
  - Added award filters (`awards`, `award_years`, `award_won`) to `TraktSmartListFilters`.

- **People Show Episode Credits (`client.People`)**
  - Added `GetPersonShowEpisodeCreditsAsync` (`GET /people/{id}/shows/{show_id}/episodes`) with pagination and extended info support.

- **Follow & Recommend People (`client.People`, `client.Users`, `client.Recommendations`)**
  - Added `FollowPersonAsync` (`POST /people/{id}/follow`) and `UnfollowPersonAsync` (`DELETE /people/{id}/follow`) to `TraktPeopleModule`.
  - Added `GetFollowedPeopleAsync` (`GET /users/me/following/people`) and `GetFollowedPeopleTitlesAsync` (`GET /users/me/following/people/titles`, paginated) to `TraktUsersModule`.
  - Added `GetPeopleRecommendationsAsync` (`GET /recommendations/people`), `HidePersonRecommendationAsync` (`POST /recommendations/people/{id}/hide`), and `UnhidePersonRecommendationAsync` (`DELETE /recommendations/people/{id}/hide`) to `TraktRecommendationsModule`.

### Added & Updated Data Models

- **Awards Models**
  - Added `TraktAward`, `TraktAwardCeremony`, `TraktUpcomingCeremony`, `TraktTitleAward`, `TraktPersonAward`, `TraktAwardCatalogCeremony`, and `TraktAwardCatalogAward`.
  - Added `TraktAwardKind` and `TraktAwardMediaType` enumerations.
- **Recommendation Models**
  - Added `TraktAnticipatedMovieRecommendation`, `TraktAnticipatedShowRecommendation`, and `TraktAnticipatedMediaRecommendation` (including `FollowedPeople` / `followed_people`).
- **Smart List Models**
  - Added `Awards`, `AwardYears`, and `AwardWon` to `TraktSmartListFilters`.
- **Notes, Comments & Hidden Items Models**
  - Added `WatchedAt`, `CollectedAt`, `RatedAt`, and `Rating` to `TraktNoteAttachedTo`.
  - Added `Person`, `Comment`, and `User` to `TraktCommentItem` (and `Person`, `Comment`, `User` values to `TraktCommentObjectType`).
  - Added optional `HiddenAt` to `TraktUserHiddenItemsPostMovie`, `TraktUserHiddenItemsPostShow`, `TraktUserHiddenItemsPostSeason`, and `TraktUserHiddenItemsPostShowSeason`.
- **Not Found Response Models**
  - Added optional `Title`, `Year`, and `Seasons` (`TraktPostResponseNotFoundShowSeason`, `TraktPostResponseNotFoundShowEpisode`) to `TraktPostResponseNotFoundShow`, `TraktPostResponseNotFoundSeason`, and `TraktPostResponseNotFoundEpisode`, and `Title`/`Year` to `TraktSyncRatingsPostResponseNotFoundShow`, to preserve show-shaped `not_found` entries returned by the Trakt API.
- **User Statistics Model**
  - Added optional `ListComments` (`list_comments`) to `TraktUserStatistics`.
- **Lists & Response Headers**
  - Added optional `TotalRuntime` (`total_runtime`) to `TraktList`.
  - Added `ListTotalRuntime` (`X-List-Total-Runtime` response header) to `ITraktResponseHeaders`, `TraktResponseHeaders`, and `TraktResponse`.
  - Added `TraktCleanupReason`, `TraktCleanupReasonType`, and optional `CleanupReasons` (`cleanup_reasons`) to `TraktListItem` and `TraktWatchlistItem`.
  - Added `TraktSortBy.ForYou` (`for_you`) and `TraktSortBy.Cleanup` (`cleanup`) watchlist VIP sort values.
- **People Models**
  - Added `TraktPersonShowEpisodeCredit`.
  - Added optional `Followable` (`followable`) to `TraktPerson`.
  - Added `TraktFollowedPerson`, `TraktFollowedPersonTitle`, `TraktFollowedPersonTitleCredit`, `TraktRecommendedPeople`, `TraktRecommendedPerson`, `TraktRecommendedPersonTitle`, and `TraktSyncPeopleLastActivities` (exposed as `People` on `TraktSyncLastActivities`).
  - Added `TraktPersonTitleType`, `TraktFollowedPersonRole`, `TraktRecommendedPersonRole`, and `TraktPeopleRecommendationSource` enumerations.

### Breaking Changes

- Renamed `Id`/`Ids` to `ID`/`IDs` in the method and property names that still used them (e.g. `GetIDLookupResultsAsync`, `ClientID`). JSON property names are unchanged.
- Renamed the method parameters that still used `Id`/`Ids` to `ID`/`IDs` (e.g. `listIds` → `listIDs`, `listIdOrSlug` → `listIDOrSlug`, `clientId` → `clientID`, `commentId` → `commentID`), which breaks only the calls with named arguments, and the `ParamName` of the `ArgumentException` thrown for them.
- Renamed `TraktYounifyConnection.Vip` to `VIP`, `TraktVipVeteranTitle` to `TraktVIPVeteranTitle` (with its extensions and JSON converter) and `TraktApiVipValidationException` to `TraktApiVIPValidationException`, like `TraktUser.VIP`. JSON property names are unchanged.
- Renamed `RtMeters`, `RtUserMeters`, and `MalRatings` in `TraktSmartListFilters` to `RottenTomatoesMeters`, `RottenTomatoesUserMeters`, and `MALRatings`.
- `TraktUserComment` no longer inherits from `TraktCommentItem` and declares its own properties directly.
- Removed `TraktCommentSortOrder.Watched`, which is rejected with `400 invalid_sort` by the Trakt API on all comment endpoints.
- Removed deprecated hot and streaming chart endpoints (`GetHotMoviesAsync`, `GetStreamingMoviesAsync`, `GetHotShowsAsync`, `GetStreamingShowsAsync`) and their models (`TraktHotMovie`, `TraktStreamingMovie`, `TraktHotShow`, `TraktStreamingShow`) as they are no longer served by the Trakt API.
- Removed all retired Plex settings endpoints (`GetPlexSettingsAsync`, `UpdatePlexSettingsAsync`, `ConnectPlexAsync`, `DisconnectPlexAsync`, `GetPlexServersAsync`, `GetPlexServerAccountsAsync`, `SyncPlexAsync`) and their models (`TraktPlex*`) as they are no longer served by the Trakt API.
- Removed retired saved filters endpoint and types (`GetSavedFiltersAsync`, `TraktUserSavedFilter`, `TraktFilterSection`) and `TraktUserBrowsingSettings.HideUnsavedFiltersPrompt` as saved filters are retired by the Trakt API (`410 saved_filters_retired`).
- Removed the retired sandbox/staging environment (`TraktSandboxContext`, `TraktContext.CreateForSandbox`, `TraktClient.CreateForSandbox`, `HttpClientFactoryExtensions.AddTraktSandboxClient`, and the `TraktNET:Sandbox` configuration key) because `api-staging.trakt.tv` is no longer served by Trakt.
- Changed `MinutesLeft` in `TraktShowStats` and `TraktSeasonStats` from `uint?` to `int?`, because the Trakt API can return negative values (e.g. in `GET /sync/progress/watched`), which made deserialization throw a `JsonException`.
- `BestID` of `TraktShowIDs`, `TraktMovieIDs`, `TraktPersonIDs`, `TraktSeasonIDs`, `TraktEpisodeIDs`, `TraktNetworkIDs`, and `TraktStudioIDs` no longer falls back to the TMDB or TVDB ID, because the Trakt API does not accept them in request URLs and interpreted them as Trakt IDs, returning a different item. Methods that take an IDs object now throw an `ArgumentException` if only TMDB or TVDB IDs are set; use `client.Search.GetIDLookupResultsAsync` to resolve them first.
- The string representations no longer contain secrets, so that they can be logged: `TraktAuthorization.ToString()` returns `valid access token (valid until ...)` instead of the access token, and `TraktDevice.ToString()` returns the user code instead of the device code. The records derived from them, the OAuth posts (`TraktAuthorizationPost`, `TraktAuthorizationPollPost`, `TraktAuthorizationRefreshPost`, `TraktAuthorizationRevokePost`) and `TraktPkceChallenge` print their tokens, codes, code verifiers and client secrets as `***`. Use `AccessToken` or `AsBearerToken()` to read the access token.
- `TraktListItem`, `TraktListLike`, `TraktNoteItem` and `TraktNotePost` are `record class` types, like every other model: they are compared by value instead of by reference (`Equals`, `==`, `GetHashCode`, e.g. in a `HashSet` or as dictionary keys), `ToString()` prints their properties, and they support `with` expressions.
- Removed from the public API the members and types that were public only by mistake, so they are no longer part of the package: the `Get*ImplAsync` methods of `TraktCalendarModule` and `CreateAuthorizationUrlCore`/`CreateAuthorizationUrlWithDefaultStateCore` of `TraktAuthModule` (use their public `Get*Async` and `CreateAuthorizationUrl*` methods), the `*JsonSerializerContext` classes, and the `CreateExceptionMessage` and `CreateReasonPhrase` methods of `TraktApiException`.
- `TraktContext` and `TraktDefaultContext` are internal, the constructors of the modules (e.g. `TraktMoviesModule`) are internal and `BaseModule` was removed, so the modules are only created by `TraktClient` (`client.Movies`, `client.Sync`…), like the context, which `TraktClient.Context` already kept internal. Use `TraktClient.Create` or `new TraktClient(...)` to create a client.
- `RequiredMemberAttribute` and `CompilerFeatureRequiredAttribute` (namespace `System.Runtime.CompilerServices`) are internal and only compiled for the targets before .NET 7, which lack them, so they no longer conflict with those of the runtime or of other libraries.
- Removed `TraktApiException.RequestMessage`: the request message holds the access token in its headers and, in the OAuth endpoints, the client secret, the refresh token, the authorization code or the code verifier in its content, which were exposed by the exception (e.g. in logs that serialize its properties). Use `RequestUri` and `HttpMethod`, which the exception keeps.
- `TraktClient.AntiForgeryToken` is 32 cryptographically random bytes, Base64url encoded (43 characters), instead of a GUID, and each authorization URL created with the default state (`CreateAuthorizationUrlWithDefaultState` and `CreateAuthorizationUrlWithDefaultStateAndPkce`) gets a new one, so that no state is used for two authorizations: read it after creating the URL, not before. A call with invalid arguments keeps the state of the last URL.
- `TraktApiException.ReasonPhrase` is the reason phrase of the server (e.g. `Not Found`), as documented, instead of the description of the error, which stays in `Message` (e.g. `Trakt API request failed. Not Found - method exists, but no record found`).
- `TraktApiAuthenticationOAuthException` and `TraktApiAuthenticationDeviceException` derive from `TraktApiAuthenticationException`, which is no longer sealed, so that `catch (TraktApiAuthenticationException)` catches every authentication error, not only the `404` of `RevokeAuthorizationAsync`.
- `TraktClient.Create`, the `TraktClient` constructor and `AddTraktClient(clientID, clientSecret, userAgent)` throw an `ArgumentException` for an empty or whitespace `userAgent`, as the setter of `TraktClient.UserAgent` does, instead of using the default user agent. Only `null` uses the default (an empty `TraktNET:UserAgent` in the configuration is still `null`).
- The `ArgumentException` thrown for an invalid argument has the name of the argument as `ParamName` (e.g. `clientID`) and its message on every target framework, instead of `value` (or `argument`) and, on .NET 8 and later, the generic message. A `null` value throws an `ArgumentNullException` (which is an `ArgumentException`) on every target framework, not only on .NET 8 and later.

### Improvements & Fixes

- **Postman Collection**
  - Updated collection to v2.3.0 with anticipated recommendations and awards requests.

- **Episodes & Seasons**
  - `ToString()` of `TraktEpisode`, `TraktEpisodeMinimal`, and `TraktSeason` no longer ends with `": "` when there is no title (e.g. `S01E01`).

- **Sync (`client.Sync`)**
  - Added optional `extendedInfo` parameter support (`extended=images`) and made `description` optional/nullable in `UpdateWatchlistAsync` (`PUT /sync/watchlist`).

- **Checkin (`client.Checkins`)**
  - `CheckIntoEpisodeAsync` now accepts an episode identified by the show IDs and the episode's season and number, as the Trakt API does, and no longer requires the episode IDs. An episode without IDs and without this alternative now throws `TraktPostValidationException` instead of `ArgumentException`.

- **Request Bodies**
  - Properties with a `null` value are no longer sent in request bodies (e.g. `"spoiler":null` or `"privacy":null`), so the Trakt API applies its own defaults.
  - `null` notes are still sent in `UpdateFavoriteItemAsync`, `UpdateWatchlistItemAsync`, and `UpdatePersonalListItemAsync`, where they delete the current notes.
  - `TraktPerson.Age` is computed from the birthday and is no longer serialized, so person payloads no longer send `"age":0`.
  - Request bodies are serialized with the source generation contexts, as responses already were, instead of reflection, so they also work in Native AOT and trimmed applications (.NET 6 and later). `UpdatePersonalListAsync` sets its body through the request payload, like every other request.

- **Native AOT & Trimming**
  - The assemblies are now marked as trimmable (.NET 6 and later), and the trim (.NET 6 and later) and AOT (.NET 8 and later) analyzers run on their build: `IsTrimmable` and `IsAotCompatible` were never set, because their condition read `DefineConstants` before the SDK defines the target framework symbols.

- **Dependency Injection (`AddTraktClient`)**
  - `AddTraktClient(IConfiguration)` no longer fails when `TraktNET:ClientSecret` is missing: a missing or empty client secret is `null`, as in `TraktClient.Create`, so a client with only a client ID can use the endpoints that don't need the secret. It also reads `TraktNET:UserAgent`, and a missing client ID throws an `ArgumentException` that names its key.
  - The `clientSecret` parameter of `AddTraktClient(clientID, clientSecret, userAgent)` is optional and nullable.
  - The values are validated when registering without creating a context with all its modules, which was only used to name the HTTP clients.
  - The HTTP clients have constant names, `HttpClientFactoryExtensions.HttpClientName` (`TraktNET`) and `AuthHttpClientName` (`TraktNET.Auth`), instead of a new GUID in each registration, so they can be configured with `services.AddHttpClient(HttpClientFactoryExtensions.HttpClientName)`.
  - The configuration added to the returned `IHttpClientBuilder` (e.g. a timeout, resilience or delegating handlers), and the defaults of all clients (`ConfigureHttpClientDefaults`), also apply to the client of the authorization requests (`client.Auth`), which only keeps its own base address. They are applied once, also when `AddTraktClient` is called twice.
  - A resolved client no longer creates the default HTTP client provider, which `AddTraktClient` replaced right away: a context creates it on first use.

- **User Agent (`TraktClient.UserAgent`)**
  - The user agent may contain spaces, as most user agents do (e.g. `MyApp/1.0 (Windows NT 10.0)`). It is validated with the parser of the `User-Agent` header, so an invalid value throws an `ArgumentException` when it is set, instead of a `FormatException` in the first request.

- **HTTP Requests**
  - The responses are compressed: the HTTP handler of the default provider and the primary handlers registered by `AddTraktClient` decompress them automatically (all methods on .NET 5 and later, gzip and deflate on .NET Standard), so the large responses (e.g. the collection, the history, the watched shows) are several times smaller.
  - The request messages are disposed with their content after the request, also when a `TraktApiException` is thrown.
  - On .NET Framework, the `ContentHeaders` of an exception for a response without content have no `Content-Type` (instead of `text/plain`) and can be read after the response is disposed (`ContentLength` threw an `ObjectDisposedException`).
  - The HTTP handler of the default provider and the primary handlers registered by `AddTraktClient` no longer store cookies: they are shared by every client and user of the process, so a cookie of a response (e.g. of Cloudflare) was sent with the requests of the other clients. The Trakt API doesn't use cookies.
  - The `RequestUri` of the `TraktApiAuthenticationDeviceException` thrown by `PollForAuthorizationAsync` (polling timed out or unexpected status code) is the URI of the request, instead of `null`.

- **Device Authentication (`PollForAuthorizationAsync`)**
  - The device code expires by the clock: the time of the requests counts too, not only the sum of the intervals, and the polling times out without waiting for the next poll when the code expires before it. A code that expires between the polls throws a `TraktApiAuthenticationDeviceException` instead of a `TraktRequestValidationException`, as the device is only validated before the first poll.
  - Each pending response is released before waiting for the next poll, instead of at the end of the polling.
  - A `200` response without an authorization (no content, an empty one or `null`) throws a `TraktApiAuthenticationDeviceException`, instead of failing to read the JSON, or returning a response without content and setting `TraktClient.Authorization` to `null`.

- **Responses (`TraktResponse`, `TraktListResponse`, `TraktPagedResponse`)**
  - The implicit conversion to `bool` of a `null` response is `false`, instead of throwing a `NullReferenceException`.
  - `HasPreviousPage` is `false` for a response without pages (`PageCount` is `0`), whatever the requested page.

- **JSON Serialization**
  - The serializer context factory finds the context of a type by asking the contexts for it, and caches the result, instead of looking it up in about 1,250 lines of type sets duplicated for .NET 8+ and .NET 6/7, which had to be kept in sync with the contexts by hand. A model now only needs to be registered in its context, and the models contained in others (e.g. `TraktConnections`, `TraktShowStats`) are found too.
  - The array responses are deserialized with the context of the list, instead of the context of its item.
  - The JSON converters of `TraktCalendarGroup` and `TraktSmartListItemType` are registered in the serializer options, like those of every other enum, so they are written with their API values (e.g. `"day"`) instead of numbers.
  - New tests check that every model of the serializer contexts is a record and that every enum has its converter in the serializer options.

- **Dates**
  - A `DateTime` without a kind (`DateTimeKind.Unspecified`, e.g. `new DateTime(2026, 3, 15)`) is read as UTC in the request parameters, the filters, `TraktWatchedAt`, `TraktCollectedAt` and `TraktAuthorization.CreateWith`, instead of being shifted by the time zone of the machine (e.g. a date at midnight to the previous day). A local time is still converted to UTC.
  - `TraktAuthorization.CreateWith` throws an `ArgumentOutOfRangeException` for a creation date before 1970-01-01 (UTC) (e.g. `default(DateTime)`), instead of creating a timestamp far in the future.
  - `TraktPerson.Age` is zero when the date of death is before the birthday, instead of a wrong positive age, and is computed from the local date without formatting and parsing it.

- **Filters (`TraktFilter`)**
  - The values of the lists (e.g. `Studios`, `People`, `Certifications`, `Genres`) and of the enumerations (e.g. `status=returning%20series`) are escaped, so a value can't add parameters or items to the query.
  - The boolean values and the numbers don't depend on the culture of the thread.

- **Validation & Headers**
  - The values of the URI path (e.g. a slug, a username, a list ID or a country code) are escaped, so a value with `/`, `?` or `#` can't change the endpoint or add a query, which would send the access token to another endpoint. A value that is a dot segment (`.` or `..`) throws a `TraktRequestValidationException`, as it would remove segments of the path even escaped.
  - The client ID, redirect URI, state, PKCE values, tokens and other values validated against spaces reject any whitespace (tabs, line breaks…), not only spaces.
  - The numeric response headers (e.g. pagination, `X-List-Total-Runtime`) are parsed as digits with the invariant culture.
  - The dates of the response headers (`X-Start-Date`, `X-End-Date`) without an offset are read as UTC, as every date of the Trakt API, instead of as dates of the time zone of the machine.
  - `RetryAfter` also reads the `Retry-After` header as an HTTP date (the seconds until then, rounded up; zero for a date in the past, and `uint.MaxValue` for a date beyond the range of the seconds).
  - A response header without values is ignored, instead of throwing an `InvalidOperationException`.
  - `PollForAuthorizationAsync` is tested to reject a device without interval before polling, which would otherwise send the requests without waiting.

- **Source Generation**
  - The hash code of the arrays cached by the incremental generators is computed from their values, instead of being the same for every array, and no longer throws for `null` values.
  - Required `bool` and `DateTime` request members are no longer validated against `null`, which a value type never is.
  - The diagnostics for conflicting request property attributes and an empty request URI path point to the property or the attribute usage, instead of having no location or pointing to the attribute declaration.
  - Unused code and unreachable checks were removed.
  - The members of the generated enum JSON converters (`CanConvert`, `Read`, `Write`) inherit their XML documentation (`<inheritdoc />`).
  - The flags enums (`TraktExtendedInfo`, `TraktSearchFields`, `TraktSearchResultType`) convert combinations of flags: `ToJson()` and `ToURI()` return their comma-separated values (e.g. `full,images`) instead of `null` or an empty string, and `To<Enum>()` and the JSON converters read them (e.g. `"full,images".ToTraktExtendedInfo()`) instead of returning `None`. A value with bits that are not flags of the enum has no value, instead of the values of its known flags.
  - `AsQuery()` returns an empty string for a value without a URI value (e.g. an unknown value), instead of a query without value (e.g. `type=`).
  - The JSON converters of the enums which read numbers skip another value (e.g. an object or an array), so that the reader continues after it, and read the numbers of the members without reflection.
  - The integers of the request paths and queries are formatted with the invariant culture, instead of the culture of the thread.
  - The omitted optional placeholders of a request path no longer leave a slash at its start or end, or two slashes when two of them are omitted in a row.

- **NuGet Packages & Documentation**
  - Every public type and member of the libraries has XML documentation, and a missing one is reported again (`CS1591`) in their build, which suppressed it. Fixed the comments that were not XML documentation (e.g. `TraktCalendarMovie.Released`, `TraktListSortOrder.Added`).
  - `Trakt.NET.Ex.HttpClientFactory` depends on `Microsoft.Extensions.Configuration.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` instead of the full packages, and on .NET Standard no longer on `System.Text.Json` and `System.Net.Http.Json` directly, which it gets through `Trakt.NET.Ex`. It has its own description and tags. An application that used `ConfigurationBuilder` or `ServiceCollection` only through this package must reference `Microsoft.Extensions.Configuration` or `Microsoft.Extensions.DependencyInjection`.
  - The API reference documents `Trakt.NET.Ex.HttpClientFactory` (`HttpClientFactoryExtensions`), and is generated from the newest target framework of the libraries (now .NET 11, instead of .NET 9), which is computed from the list of target frameworks, so neither `docfx.json` nor the workflow names a version.
  - The NuGet package analysis runs on `dotnet pack` (`NoPackageAnalysis` removed) and reports no warnings.
  - The packages no longer require accepting the MIT license when they are installed (`PackageRequireLicenseAcceptance` is `false`).
  - Updated the package copyright of José Fariña and Contributors to 2025 - 2026.

- **Tests**
  - Module tests now verify the request body sent to every write endpoint, and JSON tests verify the serialization of every request model against `_request.json` and `_request_minimal.json` fixtures.
  - The tests also run on Linux (net11.0) in the CI, and the paths of the JSON fixtures are written with `/` and the exact casing of their file names, so that they are found on every platform.
  - The source generator tests cover its models and the remaining request and enum cases, raising its coverage from 90.5% to 99.8%.
  - The library tests run on .NET 8 and later without the reflection of System.Text.Json, like a Native AOT application, and `TestUtility.SerializeObject` serializes with the source generation contexts. Tests of a converter alone enable the reflection explicitly with `TestUtility.CreateConverterOptions`.
  - New tests check that the serializer context factory finds every model of the contexts in a context that serializes it.

## [2.2.0] - 2026-11-09

### New Features & API Endpoints

- **Year and Month in Review (`client.Users`)**
  - Added support for Year in Review across year ranges (`GET /users/{id}/yir/{year}/{year_end}`) via `GetYearInReviewRangeAsync`.
  - Added support for All-Time Year in Review (`GET /users/{id}/yir/all`) via `GetYearInReviewAllAsync`.
  - Added `slurm` query parameter support across all review endpoints (`mir`, `yir`, `yir` range, and `yir` all-time).

- **Person Social IDs & Language Filter (`client.People`)**
  - Added `TraktPersonSocialIDs` to `TraktPerson` for social network identifiers (Twitter, Facebook, Instagram, YouTube, TikTok).
  - Added `language` parameter support to person summary requests.

- **User Avatar Removal (`client.Users`)**
  - Added support for deleting custom user avatars (`DELETE /users/avatar`) via `DeleteAvatarAsync`.

- **Personalized Related Media (`client.Movies`, `client.Shows`)**
  - Added `personalized` boolean query parameter to related movies (`GetRelatedMoviesAsync`) and related shows (`GetRelatedShowsAsync`).

- **OAuth & PKCE Authentication (`client.Auth`)**
  - Migrated OAuth endpoints to `auth.trakt.tv`.
  - Added support for Proof Key for Code Exchange (PKCE) with code challenges and code verifiers.

- **List Items & Notes (`client.Users`)**
  - Added support for optional `notes` when adding items to personal lists.

- **Show Progress Reset (`client.Sync`)**
  - Added support for optional `reset_at` timestamp when resetting show progress.

- **Social Activity Rating (`client.Users`)**
  - Added support for `extended=rating` on user social activities (`UserRating` on `TraktUserActivity`).

### Added & Updated Data Models

- **Review Models (`TraktUserAllTimeYearInReview`, etc.)**
  - Added comprehensive models for all-time and range reviews: `TraktUserAllTimeYearInReview`, `TraktUserReviewAllTimeGlobalTop`, `TraktUserReviewAllTimeListProgress`, `TraktUserReviewAllTimeReleaseYears`, `TraktUserReviewCompany`, `TraktUserReviewDecadeCount`, `TraktUserReviewDistributions`, `TraktUserReviewGenreCount`, `TraktUserReviewGenreItem`, `TraktUserReviewGenres`, `TraktUserReviewGlobalTopMovie`, `TraktUserReviewGlobalTopShow`, `TraktUserReviewListProgress`, `TraktUserReviewMostWatched`, `TraktUserReviewMostWatchedMovie`, `TraktUserReviewMostWatchedShow`, `TraktUserReviewRatingCount`, `TraktUserReviewReleaseYears`, `TraktUserReviewTopRated`, `TraktUserReviewTopRatedMovie`, `TraktUserReviewTopRatedShow`, `TraktUserReviewYearCount`, and `TraktUserReviewYearlyPlayCount`.
- **People Models**
  - Added `TraktPersonSocialIDs` model for social media profile links.
- **Naming Unification**
  - Standardized identifier properties to `ID` with `[JsonPropertyName("id")]` across data models (`TraktListItem`, `TraktWatchlistItem`, `TraktUserActivity`, `TraktUserSync`, `TraktSearchRecentPost`, `TraktTrendingSearchResult`, `TraktSmartListTemplate`, `TraktSyncPlaybackProgressItem`, `TraktPlexServer`, `TraktUserFollowRequest`, `TraktWatchnowWebos`, `TraktYounifyConnection`).

### Improvements & Fixes

- **Authentication & Security**
  - Automatically save acquired credentials to client context in `PollForAuthorizationAsync`.
  - Avoid sending empty `Bearer` authorization headers when tokens are invalid or revoked.
  - Added `ConfigureAwait(false)` in `RefreshAuthorizationAsync` and eliminated synchronous `.Result` calls in URL building.
  - Fixed XML documentation for `TraktAuthorization.IsExpired`.
- **Sync & Collection Alignment**
  - Aligned collection add and remove payload contracts with upstream API specifications.
  - Formatted user history start and end timestamps using full ISO-8601 UTC format.
  - Fixed handling of OpenAPI string date formats and nullable user statistics.
- **Request & Parameter Handling**
  - Properly URL-encode string query parameters and filter text values.
  - Allow zero-bounded filter ranges in `TraktFilter`.
  - Skip empty enum filter parameters when all values are `Unspecified`.
  - Correctly dispose `HttpResponseMessage` instances when request execution throws.
- **HttpClientFactory Integration**
  - Isolated `TraktContext` per dependency injection client instance and ensured default `Accept: application/json` headers.
- **Diagnostics & Error Handling**
  - Included HTTP reason phrase in `TraktApiNotFoundException` messages.
  - Use last pending response for device polling timeout exception.
- **Postman Collection**
  - Renamed and updated collection to v2.2.0 with all new endpoints and parameters.

## [2.1.0] - 2026-10-24

### New Features & API Endpoints

- **Smart Lists Enhancements (`client.SmartLists`)**
  - Added support for Smart List templates (`GET /lists/smart/templates`) and drafts summary (`GET /lists/smart/drafts/summary`).
  - Added support for converting static lists into Smart Lists (`POST /lists/{id}/convert`).
  - Expanded Smart List filters and sources (`TraktSmartListFilters`, `TraktSmartListSource`) with sort, type, streaming region, parental filters, and additional filter dimensions.

- **Sync & Users Collection / Watched (`client.Sync`, `client.Users`)**
  - Added support for the unified media collection endpoint (`GET /sync/collection/media`).
  - Added support for the minimal watched shows endpoint (`GET /users/{id}/watched/shows`).
  - Added pagination (`page` and `limit`) support to movie and episode collection endpoints.
  - Added media item support for favorite items.

- **Calendar Grouping (`client.Calendar`)**
  - Added `TraktCalendarGroup` (`group=day`) parameter and grouped episode response support (`TraktEpisodeType.FullSeason`, `TraktEpisodeType.MultipleEpisodes`, and collapsed `Episodes` collection).

- **Comments & Reactions (`client.Comments`)**
  - Added `TraktCommentGif` support (`gif` with `slug`, `width`, and `height`) on comment creation, replies, and responses.
  - Added language filter parameter support for comments endpoints.
  - Updated comment reaction add endpoint to accept `204 No Content`.

- **Ratings & Recommendations (`client.Sync`, `client.Recommendations`)**
  - Added support for nested season and episode ratings under shows, `rated_at` on sync ratings add, and `show` echo in `not_found` for nested misses.
  - Added support for `extended=all` ratings response variants (nested `trakt` rating object and external rating providers).
  - Added seasonal `theme` parameter support on recommendation feeds.

- **Media & Translations (`client.Media`, `client.Movies`, `client.Shows`)**
  - Unified media refresh endpoints (`POST /movies/{id}/refresh`, `POST /shows/{id}/refresh`) with optional `images` query parameter.
  - Updated translations `language` filter to be an optional query parameter.

- **Users & Lists Filtering (`client.Users`)**
  - Added pagination and sort parameters (`sort_by`, `sort_how`) support for user personal lists.
  - Added filter support to watched history, playback progress, and list items, plus `hide` filter support on watchlist endpoints.
  - Fixed support for adding and deleting user saved filters.

### Added & Updated Data Models

- **Shows & Seasons (`TraktShow`, `TraktCollectionShow`, `TraktSeason`)**
  - Added `Ending` (`TraktShowEnding`), `LastAired`, and `TotalRuntime` to `TraktShow` and `TraktCollectionShow`.
  - Added `TotalRuntime` to `TraktSeason`.
- **Users & Settings (`TraktUser`, `TraktCollectionUser`, `TraktUserSettings`)**
  - Added VIP veteran status properties (`VIPVeteranSince`, `VIPVeteranYears`, `VIPVeteranTier`, `VIPVeteranTitle`, `VIPGraceEndsAt`) and `Email` to `TraktUser` and `TraktCollectionUser`.
  - Added `ShareCode` and `WatchOnlyOnce` to `TraktAccountSettings`.
  - Added `Locale` and `ShowRatingPrompt` to `TraktUserBrowsingSettings`.
  - Added `ServerLimit` to `TraktPlexSync`.
  - Updated `TraktUserStatistics` and Year/Month in Review (`TraktUserYearInReview`, `TraktUserMonthInReview`) models with new API fields.
- **General & Enums**
  - Added `TraktStreamingRank` support for streaming chart rankings.
  - Added `TraktAvailableOn.Digital` (`digital`) enum value.
  - Added `TraktExtendedInfo.Markdown` support for person summaries.

### Removed / Deprecated

- Removed deprecated people lists endpoint (`GET /people/{id}/lists`) and unused endpoints.

### Improvements & Fixes

- Improved `HttpClient` lifecycle management in `TraktClient` and `HttpClientProvider`.
- Fixed `TraktShowCollectionProgress` response deserialization.
- Added missing `[JsonIgnore]` attributes on `TraktCollectionMovie` and `TraktCollectionShow` delegated properties and expanded unit test coverage across enums, modules, requests, and collection models.

## [2.0.0] - 2026-09-01

### Major Features & Architectural Changes

- **100% Trakt.tv API v2 Coverage & New API Modules**
  - **`SmartLists`** (`client.SmartLists`): Added complete support for Trakt Smart Lists management, creation, update, and item filtering.
  - **`SocialRecommendations`** (`client.SocialRecommendations`): Added support for friend & social graph recommendations for movies and shows.
  - **`Notes`** (`client.Notes`): Added support for Trakt Notes API (creating, updating, and attaching personal notes to movies, shows, seasons, episodes, people, and lists).
  - **`Team`** (`client.Team`): Added support for Trakt Team staff and contributor information.
  - **`Watchnow`** (`client.Watchnow`): Added support for WatchNow streaming source providers, offers, and regional sources. *(Note: Documented for API visibility; availability may depend on Trakt backend access level).*
  - **`Younify`** (`client.Younify`): Added support for Younify streaming service connections, syncing, and account management.
  - **`Users` / `Sync` Extensions**: Added Plex integration (`client.Users.GetPlexSettingsAsync()`, `ConnectPlexAsync()`, `SyncPlexAsync()`), Data Syncs history & undo, Saved Filters (VIP), Year/Month in Review, Favorites (`client.Sync.GetFavoritesAsync()`), Blocked Users, Follow Requests, and User Hidden Items.

- **Migration to Concrete Record Data Models (Zero-Allocation Architecture)**
  - Replaced all legacy `ITrakt...` data model interfaces with strongly-typed C# `record class` types (`TraktShow`, `TraktMovie`, `TraktEpisode`, `TraktSeason`, `TraktPerson`, `TraktUser`, `TraktList`, etc.).
  - Unified root namespace to `TraktNET`.
  - Zero allocation overhead, enhanced type safety, and native record immutability.

- **Comprehensive Media Image Support**
  - Full support for retrieving media image URLs across all Trakt objects (Shows, Movies, Seasons, Episodes, People, Users, Lists).
  - Introduced `TraktExtendedInfo.Images` to query image metadata in API requests.
  - Concrete image data models (`TraktShowImages`, `TraktMovieImages`, `TraktEpisodeImages`, `TraktSeasonImages`, `TraktPersonImages`, `TraktUserImages`, `TraktListImages`).

- **High-Performance System.Text.Json Source Generation (`Trakt.NET.SourceGeneration`)**
  - Custom Roslyn Source Generator generating compile-time `System.Text.Json` serializer contexts with zero reflection.
  - Significantly reduced startup latency and memory footprint for JSON serialization and deserialization.

- **Full Native AOT & Assembly Trimming Compatibility**
  - Built with `IsTrimmable` (.NET 6+) and `IsAotCompatible` (.NET 8+) enabled.
  - Fully compatible with ahead-of-time (Native AOT) compilation in modern .NET applications.

- **Modern .NET Target Frameworks Support**
  - Native target support for .NET 6.0, .NET 7.0, .NET 8.0, .NET 9.0, and .NET 10.0, as well as .NET Standard 2.0 / 2.1 and .NET Framework 4.7.2 / 4.8.1.

- **Modernized Testing Suite**
  - Comprehensive unit test suite with 75,000+ tests covering all modules, JSON readers/writers, request builders, and source generation.
