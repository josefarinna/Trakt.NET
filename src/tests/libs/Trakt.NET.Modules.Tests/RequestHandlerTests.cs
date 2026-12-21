using System.Globalization;
using System.Net;
using System.Text;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET
{
    public sealed class RequestHandlerTests
    {
        private const string CheckinUri = "checkin";
        private const string GetFriendsUri = "users/sean/friends";
        private const string MovieGenresUri = "genres/movies";
        private const string Username = "sean";
        private const string RateLimitHeader = "X-Ratelimit";
        private const string RetryAfterHeader = "Retry-After";
        private const string RateLimitJson = """{"name":"UNAUTHED_API_GET_LIMIT","period":300,"limit":1000,"remaining":0,"until":"2026-01-01T12:00:00Z"}""";
        private const string InvalidJson = "not valid json";
        private const uint SmartListID = 123456U;
        private const string SmartListUri = "smart-lists/123456";

        private static readonly TraktMovieCheckin s_movieCheckin = new() { Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 28U } } };

        [Fact]
        public async Task TestCheckinConflictExceptionContainsExpiresAt()
        {
            TraktClient client = ModuleTestUtility.GetClient(CheckinUri,
                _ => CreateResponse(HttpStatusCode.Conflict, """{"expires_at":"2026-01-01T12:00:00Z"}"""));

            Func<Task<TraktResponse<TraktMovieCheckinResponse>>> act = () => client.Checkins.CheckIntoMovieAsync(s_movieCheckin, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiCheckinException exception = await act.ShouldThrowAsync<TraktApiCheckinException>();

            exception.ExpiresAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-01-01T12:00:00Z"));
        }

        [Fact]
        public async Task TestCheckinConflictExceptionIgnoresInvalidContent()
        {
            TraktClient client = ModuleTestUtility.GetClient(CheckinUri, _ => CreateResponse(HttpStatusCode.Conflict, InvalidJson));

            Func<Task<TraktResponse<TraktMovieCheckinResponse>>> act = () => client.Checkins.CheckIntoMovieAsync(s_movieCheckin, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiCheckinException exception = await act.ShouldThrowAsync<TraktApiCheckinException>();

            exception.ExpiresAt.ShouldBeNull();
        }

        [Fact]
        public async Task TestRateLimitExceptionContainsRateLimitInfo()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.Add(RetryAfterHeader, "30");
                return response;
            });

            Func<Task<TraktListResponse<TraktUserFriend>>> act = () => client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiRateLimitException exception = await act.ShouldThrowAsync<TraktApiRateLimitException>();

            exception.RetryAfter.ShouldBe(30U);
            ValidateRateLimitInfo(exception.RateLimitInfo);
        }

        [Fact]
        public async Task TestRateLimitExceptionIgnoresInvalidContent()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ => CreateResponse((HttpStatusCode)429, InvalidJson));

            Func<Task<TraktListResponse<TraktUserFriend>>> act = () => client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiRateLimitException exception = await act.ShouldThrowAsync<TraktApiRateLimitException>();

            exception.RetryAfter.ShouldBe(0U);
            exception.RateLimitInfo.ShouldBeNull();
        }

        [Fact]
        public async Task TestResponseContainsRateLimitHeader()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation(RateLimitHeader, RateLimitJson);
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            ValidateRateLimitInfo(response.RateLimit);
        }

        [Fact]
        public async Task TestResponseIgnoresInvalidRateLimitHeader()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation(RateLimitHeader, InvalidJson);
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            response.RateLimit.ShouldBeNull();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        [InlineData(HttpStatusCode.BadRequest, typeof(TraktApiBadRequestException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(TraktApiAuthorizationException))]
        [InlineData(HttpStatusCode.Forbidden, typeof(TraktApiForbiddenException))]
        [InlineData(HttpStatusCode.MethodNotAllowed, typeof(TraktApiMethodNotFoundException))]
        [InlineData(HttpStatusCode.Conflict, typeof(TraktApiConflictException))]
        [InlineData(HttpStatusCode.Gone, typeof(TraktApiException))]
        [InlineData(HttpStatusCode.PreconditionFailed, typeof(TraktApiPreconditionFailedException))]
        [InlineData((HttpStatusCode)418, typeof(TraktApiDeniedException))]
        [InlineData((HttpStatusCode)420, typeof(TraktApiAccountLimitException))]
#if TRAKT_NET_4XX_FRAMEWORK_TARGET
        [InlineData((HttpStatusCode)422, typeof(TraktApiValidationException))]
        [InlineData((HttpStatusCode)423, typeof(TraktApiLockedUserAccountException))]
        [InlineData((HttpStatusCode)429, typeof(TraktApiRateLimitException))]
#else
        [InlineData(HttpStatusCode.UnprocessableEntity, typeof(TraktApiValidationException))]
        [InlineData(HttpStatusCode.Locked, typeof(TraktApiLockedUserAccountException))]
        [InlineData(HttpStatusCode.TooManyRequests, typeof(TraktApiRateLimitException))]
#endif
        [InlineData(HttpStatusCode.UpgradeRequired, typeof(TraktApiVIPValidationException))]
        [InlineData(HttpStatusCode.InternalServerError, typeof(TraktApiServerException))]
        [InlineData(HttpStatusCode.BadGateway, typeof(TraktApiBadGatewayException))]
        [InlineData(HttpStatusCode.ServiceUnavailable, typeof(TraktApiServerUnavailableException))]
        [InlineData(HttpStatusCode.GatewayTimeout, typeof(TraktApiGatewayTimeoutException))]
        [InlineData((HttpStatusCode)520, typeof(TraktApiCloudflareException))]
        [InlineData((HttpStatusCode)521, typeof(TraktApiCloudflareException))]
        [InlineData((HttpStatusCode)522, typeof(TraktApiCloudflareException))]
        public async Task TestThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetClient(MovieGenresUri, statusCode);

            Func<Task<TraktListResponse<TraktGenre>>> act = () => client.Genres.GetMovieGenresAsync(cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Theory]
        [InlineData("Not Found", "Resource not found - Reason Phrase: Not Found")]
        [InlineData("", "Resource not found")]
        public async Task TestNotFoundExceptionMessage(string reasonPhrase, string expectedMessage)
        {
            TraktClient client = ModuleTestUtility.GetClient(MovieGenresUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.NotFound, string.Empty);
                response.ReasonPhrase = reasonPhrase;
                return response;
            });

            Func<Task<TraktListResponse<TraktGenre>>> act = () => client.Genres.GetMovieGenresAsync(cancellationToken: TestContext.Current.CancellationToken);
            TraktApiNotFoundException exception = await act.ShouldThrowAsync<TraktApiNotFoundException>();

            exception.ShouldBeOfType<TraktApiNotFoundException>();
            exception.Message.ShouldBe($"Trakt API request failed. {expectedMessage}");

            // The reason phrase is the one of the server, not the description of the error.
            exception.ReasonPhrase.ShouldBe(reasonPhrase);
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public async Task TestOptionalOAuthAuthorizationHeader(bool ignoreOAuthIfOptional, bool expectAuthorizationHeader)
        {
            bool hasAuthorizationHeader = false;

            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, request =>
            {
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return CreateResponse(HttpStatusCode.OK, "[]");
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.IgnoreOAuthIfOptional = ignoreOAuthIfOptional;

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            hasAuthorizationHeader.ShouldBe(expectAuthorizationHeader);
        }

        [Fact]
        public async Task TestResponseContainsParsedHeaders()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation("X-Sort-By", "rank");
                response.Headers.TryAddWithoutValidation("X-Sort-How", "asc");
                response.Headers.TryAddWithoutValidation("X-Applied-Sort-By", "added");
                response.Headers.TryAddWithoutValidation("X-Applied-Sort-How", "desc");
                response.Headers.TryAddWithoutValidation("X-Start-Date", "2026-01-01T00:00:00Z");
                response.Headers.TryAddWithoutValidation("X-Private-User", "true");
                response.Headers.TryAddWithoutValidation("X-List-Total-Runtime", "15420");
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.SortBy.ShouldBe(TraktSortBy.Rank);
            response.SortHow.ShouldBe(TraktSortHow.Ascending);
            response.AppliedSortBy.ShouldBe(TraktSortBy.Added);
            response.AppliedSortHow.ShouldBe(TraktSortHow.Descending);
            response.StartDate.ShouldBe(TestUtility.ParseUTCDateTime("2026-01-01T00:00:00Z"));
            response.IsPrivateUser.ShouldBe(true);
            response.ListTotalRuntime.ShouldBe(15420U);
        }

        [Fact]
        public async Task TestResponseIgnoresInvalidHeaderValues()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation("X-Start-Date", InvalidJson);
                response.Headers.TryAddWithoutValidation("X-Private-User", InvalidJson);
                response.Headers.TryAddWithoutValidation("X-Pagination-Page", InvalidJson);
                response.Headers.TryAddWithoutValidation("X-List-Total-Runtime", InvalidJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, InvalidJson);
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.StartDate.ShouldBeNull();
            response.IsPrivateUser.ShouldBeNull();
            response.Page.ShouldBeNull();
            response.ListTotalRuntime.ShouldBeNull();
            response.RetryAfter.ShouldBeNull();
        }

        // The dates of the Trakt API are UTC: a date without an offset is not a date of the time zone of the machine.
        [Theory]
        [InlineData("2026-01-01T00:00:00Z")]
        [InlineData("2026-01-01T00:00:00")]
        [InlineData("2026-01-01T02:00:00+02:00")]
        [InlineData("2025-12-31T19:00:00-05:00")]
        public async Task TestResponseContainsUTCDateHeaders(string value)
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation("X-Start-Date", value);
                response.Headers.TryAddWithoutValidation("X-End-Date", value);
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            var expected = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            response.StartDate.ShouldBe(expected);
            response.StartDate.ShouldNotBeNull().Kind.ShouldBe(DateTimeKind.Utc);
            response.EndDate.ShouldBe(expected);
            response.EndDate.ShouldNotBeNull().Kind.ShouldBe(DateTimeKind.Utc);
        }

        // Retry-After can also be an HTTP date: the seconds until then, rounded up, or zero for a date in the past.
        [Theory]
        [InlineData(3600, 3590U, 3600U)]
        [InlineData(-60, 0U, 0U)]
        public async Task TestRetryAfterWithDate(int secondsFromNow, uint minimumSeconds, uint maximumSeconds)
        {
            string retryAfterDate = DateTimeOffset.UtcNow.AddSeconds(secondsFromNow).ToString("r", CultureInfo.InvariantCulture);

            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, retryAfterDate);
                return response;
            });

            Func<Task<TraktListResponse<TraktUserFriend>>> act = () => client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiRateLimitException exception = await act.ShouldThrowAsync<TraktApiRateLimitException>();

            exception.RetryAfter.ShouldBeInRange(minimumSeconds, maximumSeconds);
        }

        // A date beyond the range of the seconds (about 136 years) is the longest wait, instead of overflowing.
        [Fact]
        public async Task TestRetryAfterWithDistantDate()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse((HttpStatusCode)429, RateLimitJson);
                response.Headers.TryAddWithoutValidation(RetryAfterHeader, "Fri, 31 Dec 9999 23:59:59 GMT");
                return response;
            });

            Func<Task<TraktListResponse<TraktUserFriend>>> act = () => client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiRateLimitException exception = await act.ShouldThrowAsync<TraktApiRateLimitException>();

            exception.RetryAfter.ShouldBe(uint.MaxValue);
        }

        [Fact]
        public async Task TestResponseIgnoresHeadersWithoutValues()
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation("X-List-Total-Runtime", Array.Empty<string>());
                response.Headers.TryAddWithoutValidation("X-Item-Type", Array.Empty<string>());
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.ListTotalRuntime.ShouldBeNull();
            response.ItemType.ShouldBeNull();
        }

        // The numbers of the headers are only digits: no sign, thousands separator or other format of a culture.
        [Theory]
        [InlineData("+5")]
        [InlineData("-5")]
        [InlineData("1,000")]
        [InlineData("1.000")]
        [InlineData("5.0")]
        public async Task TestResponseIgnoresNumberHeaderValuesWhichAreNotDigits(string value)
        {
            TraktClient client = ModuleTestUtility.GetClient(GetFriendsUri, _ =>
            {
                HttpResponseMessage response = CreateResponse(HttpStatusCode.OK, "[]");
                response.Headers.TryAddWithoutValidation("X-List-Total-Runtime", value);
                return response;
            });

            TraktListResponse<TraktUserFriend> response = await client.Users.GetFriendsAsync(Username, cancellationToken: TestContext.Current.CancellationToken);

            response.ListTotalRuntime.ShouldBeNull();
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public async Task TestOptionalButMightBeRequiredOAuthAuthorizationHeader(bool ignoreOAuthIfOptional, bool expectAuthorizationHeader)
        {
            bool hasAuthorizationHeader = false;

            TraktClient client = ModuleTestUtility.GetClient(SmartListUri, request =>
            {
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.IgnoreOAuthIfOptional = ignoreOAuthIfOptional;

            TraktResponse<TraktSmartList> response = await client.SmartLists.GetSmartListAsync(SmartListID, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            hasAuthorizationHeader.ShouldBe(expectAuthorizationHeader);
        }
        [Fact]
        public async Task TestRequiredOAuthAuthorizationHeaderWithIgnoreOAuthIfOptional()
        {
            bool hasAuthorizationHeader = false;

            TraktClient client = ModuleTestUtility.GetClient("sync/last_activities", request =>
            {
                hasAuthorizationHeader = request.Headers.Authorization != null;
                return CreateResponse(HttpStatusCode.OK, "{}");
            });

            client.Authorization = TestConstants.MockAuthorization;
            client.IgnoreOAuthIfOptional = true;

            TraktResponse<TraktSyncLastActivities> response = await client.Sync.GetLastActivitiesAsync(TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            hasAuthorizationHeader.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRequestIsDisposedAfterSuccessfulRequest()
        {
            HttpRequestMessage? sentRequest = null;

            TraktClient client = ModuleTestUtility.GetClient(MovieGenresUri, request =>
            {
                sentRequest = request;
                return CreateResponse(HttpStatusCode.OK, "[]");
            });

            TraktListResponse<TraktGenre> response = await client.Genres.GetMovieGenresAsync(cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            IsDisposed(sentRequest.ShouldNotBeNull()).ShouldBeTrue();
        }

        [Fact]
        public async Task TestRequestWithContentIsDisposedAfterSuccessfulRequest()
        {
            HttpRequestMessage? sentRequest = null;

            TraktClient client = ModuleTestUtility.GetClient(CheckinUri, request =>
            {
                sentRequest = request;
                return CreateResponse(HttpStatusCode.Created, "{}");
            });

            TraktResponse<TraktMovieCheckinResponse> response = await client.Checkins.CheckIntoMovieAsync(s_movieCheckin, cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            IsDisposed(sentRequest.ShouldNotBeNull()).ShouldBeTrue();
        }

        // The exception only keeps the URI and the method of the request, so the request, with its secrets, is disposed too.
        [Fact]
        public async Task TestRequestIsDisposedWhenApiExceptionIsThrown()
        {
            HttpRequestMessage? sentRequest = null;

            TraktClient client = ModuleTestUtility.GetClient(CheckinUri, request =>
            {
                sentRequest = request;
                return CreateResponse(HttpStatusCode.Conflict, "{}");
            });

            Func<Task<TraktResponse<TraktMovieCheckinResponse>>> act = () => client.Checkins.CheckIntoMovieAsync(s_movieCheckin, cancellationToken: TestContext.Current.CancellationToken);
            TraktApiCheckinException exception = await act.ShouldThrowAsync<TraktApiCheckinException>();

            IsDisposed(sentRequest.ShouldNotBeNull()).ShouldBeTrue();
            exception.RequestUri.AbsolutePath.ShouldEndWith(CheckinUri);
            exception.HttpMethod.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public async Task TestRequestIsDisposedWhenOtherExceptionIsThrown()
        {
            HttpRequestMessage? sentRequest = null;

            TraktClient client = ModuleTestUtility.GetClient(MovieGenresUri, request =>
            {
                sentRequest = request;
                throw new HttpRequestException("connection failed");
            });

            Func<Task<TraktListResponse<TraktGenre>>> act = () => client.Genres.GetMovieGenresAsync(cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<HttpRequestException>();

            IsDisposed(sentRequest.ShouldNotBeNull()).ShouldBeTrue();
        }

        // A disposed request throws ObjectDisposedException, when one of its properties is set.
        private static bool IsDisposed(HttpRequestMessage request)
        {
            try
            {
                request.Method = request.Method;
                return false;
            }
            catch (ObjectDisposedException)
            {
                return true;
            }
        }

        private static HttpResponseMessage CreateResponse(HttpStatusCode statusCode, string content)
            => new()
            {
                StatusCode = statusCode,
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            };

        private static void ValidateRateLimitInfo(TraktRateLimitInfo? rateLimitInfo)
        {
            rateLimitInfo.ShouldNotBeNull();
            rateLimitInfo.Name.ShouldBe("UNAUTHED_API_GET_LIMIT");
            rateLimitInfo.Period.ShouldBe(300U);
            rateLimitInfo.Limit.ShouldBe(1000U);
            rateLimitInfo.Remaining.ShouldBe(0U);
            rateLimitInfo.Until.ShouldBe(TestUtility.ParseUTCDateTime("2026-01-01T12:00:00Z"));
        }
    }
}
