using System.Net;
using System.Text;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.AuthModule
{
    public sealed class PollForAuthorizationTests
    {
        private const string PollForAuthorizationUri = "oauth/device/token";
        private const string RequestContent = """{"code":"mockDeviceCode","client_id":"traktClientID","client_secret":"traktClientSecret"}""";
        private const string RequestContentWithoutClientSecret = """{"code":"mockDeviceCode","client_id":"traktClientID"}""";

        [Fact]
        public async Task TestPollForAuthorization()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, authorizationJson);
            client.Authorization = null;
            client.Device = TestConstants.MockDevice;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithPolling()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            client.Authorization = null;
            client.Device = TestConstants.MockDevice;

            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, HttpStatusCode.BadRequest);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithDevice()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, authorizationJson);
            client.Authorization = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(
                TestConstants.MockDevice,
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithDeviceAndClientID()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, authorizationJson);
            client.Authorization = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(
                TestConstants.MockDevice,
                TestConstants.ClientID,
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithAllParameters()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContent, authorizationJson);
            client.Authorization = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(
                TestConstants.MockDevice,
                TestConstants.ClientID,
                TestConstants.ClientSecret,
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithoutClientSecret()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContentWithoutClientSecret, authorizationJson);
            client.Authorization = null;
            client.ClientSecret = null;
            client.Device = TestConstants.MockDevice;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Fact]
        public async Task TestPollForAuthorizationWithNullClientSecretParameter()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PollForAuthorizationUri, RequestContentWithoutClientSecret, authorizationJson);
            client.Authorization = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.PollForAuthorizationAsync(
                TestConstants.MockDevice,
                TestConstants.ClientID,
                null,
                TestContext.Current.CancellationToken);

            ValidateSuccessResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiAuthenticationDeviceException))]
        [InlineData(HttpStatusCode.Conflict, typeof(TraktApiAuthenticationDeviceException))]
        [InlineData(HttpStatusCode.Gone, typeof(TraktApiAuthenticationDeviceException))]
        [InlineData((HttpStatusCode)418, typeof(TraktApiAuthenticationDeviceException))]
#if TRAKT_NET_4XX_FRAMEWORK_TARGET
        [InlineData((HttpStatusCode)429, typeof(TraktApiAuthenticationDeviceException))]
#else
        [InlineData(HttpStatusCode.TooManyRequests, typeof(TraktApiAuthenticationDeviceException))]
#endif
        public async Task TestPollForAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri, statusCode, true);
            client.Device = TestConstants.MockDevice;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWhenPollingTimesOut()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri, HttpStatusCode.BadRequest, true);

            var device = new TraktDevice
            {
                DeviceCode = TestConstants.MockDeviceCode,
                UserCode = TestConstants.MockUserCode,
                VerificationUrl = TestConstants.DeviceVerificationURL,
                ExpiresIn = 1,
                Interval = 1
            };

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(device, TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.Message.ShouldBe("Trakt API request failed. Device authorization polling timed out.");
            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            exception.RequestUri.AbsolutePath.ShouldEndWith(PollForAuthorizationUri);
            exception.HttpMethod.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForUnexpectedSuccessStatusCode()
        {
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.NoContent) { Content = new StringContent(string.Empty) });

            client.Device = TestConstants.MockDevice;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            exception.RequestUri.AbsolutePath.ShouldEndWith(PollForAuthorizationUri);
        }

        [Theory]
        [InlineData(HttpStatusCode.OK, null)]
        [InlineData(HttpStatusCode.OK, "")]
        [InlineData(HttpStatusCode.OK, "null")]
        [InlineData(HttpStatusCode.NoContent, null)]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForResponseWithoutAuthorization(HttpStatusCode statusCode, string? content)
        {
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ => new HttpResponseMessage(statusCode)
            {
                Content = content != null ? new StringContent(content, Encoding.UTF8, "application/json") : null
            });
            client.Device = TestConstants.MockDevice;
            client.Authorization = TestConstants.MockAuthorization;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(statusCode);

            // The current authorization is not replaced by a missing one.
            client.Authorization.ShouldBeSameAs(TestConstants.MockAuthorization);
        }

        [Theory]
        [InlineData("null")]
        [InlineData("")]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionForStreamedResponseWithoutAuthorization(string content)
        {
            // A content of the network is read only once, and without a Content-Length (chunked) when it is not seekable.
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new NonSeekableStream(Encoding.UTF8.GetBytes(content)))
            });
            client.Device = TestConstants.MockDevice;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.StatusCode.ShouldBe(HttpStatusCode.OK);
            exception.ResponseContent.ShouldBe(content);
            exception.Message.ShouldContain("unexpected response");
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWithoutWaitingWhenDeviceExpiresBeforeNextPoll()
        {
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ => new HttpResponseMessage(HttpStatusCode.BadRequest));
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // The device code expires in 2 seconds, before the next poll in 30 seconds.
            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(30, 2),
                TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.Message.ShouldBe("Trakt API request failed. Device authorization polling timed out.");
            stopwatch.Elapsed.ShouldBeLessThan(TimeSpan.FromSeconds(10));
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsDeviceExceptionWhenDeviceExpiresDuringSlowRequests()
        {
            // Each request takes 0.6 seconds, so the device code expires before the sum of the intervals (1 second each) reaches 3.
            // The device is not validated again between the polls, so its expiration is not a TraktRequestValidationException.
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, _ =>
            {
                Thread.Sleep(600);
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            });

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(CreateDevice(1, 3),
                TestContext.Current.CancellationToken);
            TraktApiAuthenticationDeviceException exception = await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();
            exception.Message.ShouldBe("Trakt API request failed. Device authorization polling timed out.");
            exception.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task TestPollForAuthorizationDisposesPendingResponseAndRequests()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            var pendingContent = new TrackingStringContent(string.Empty);
            var requests = new List<HttpRequestMessage>();
            bool pendingContentDisposedBeforeNextPoll = false;

            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri, requestMessage =>
            {
                requests.Add(requestMessage);

                if (requests.Count == 1)
                    return new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = pendingContent };

                pendingContentDisposedBeforeNextPoll = pendingContent.IsDisposed;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(authorizationJson, Encoding.UTF8, "application/json") };
            });

            await client.Auth.PollForAuthorizationAsync(CreateDevice(1, 60), TestContext.Current.CancellationToken);

            // The pending response is released before waiting for the next poll, and every poll request is disposed.
            pendingContentDisposedBeforeNextPoll.ShouldBeTrue();
            requests.Count.ShouldBe(2);

            foreach (HttpRequestMessage request in requests)
                await Should.ThrowAsync<ObjectDisposedException>(() => request.Content!.ReadAsStringAsync());
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsValidationExceptionWhenDeviceIsNull()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsValidationExceptionWhenDeviceIsExpiredUnused()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            var expiredDevice = new TraktDevice
            {
                DeviceCode = TestConstants.MockDeviceCode,
                UserCode = TestConstants.MockUserCode,
                VerificationUrl = TestConstants.DeviceVerificationURL,
                ExpiresIn = 0,
                Interval = TestConstants.DeviceInterval
            };

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(expiredDevice, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }

        [Fact]
        public async Task TestPollForAuthorizationThrowsValidationExceptionWhenDeviceIsInvalid()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            var invalidDevice = new TraktDevice
            {
                DeviceCode = "",
                UserCode = TestConstants.MockUserCode,
                VerificationUrl = TestConstants.DeviceVerificationURL,
                ExpiresIn = TestConstants.DeviceExpiresIn,
                Interval = TestConstants.DeviceInterval
            };

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(invalidDevice, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }

        // Without an interval, the polling would send the requests without waiting and never reach the expiration of the device.
        [Theory]
        [InlineData(0U)]
        [InlineData(null)]
        public async Task TestPollForAuthorizationThrowsValidationExceptionWhenDeviceHasNoInterval(uint? interval)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PollForAuthorizationUri);
            var deviceWithoutInterval = new TraktDevice
            {
                DeviceCode = TestConstants.MockDeviceCode,
                UserCode = TestConstants.MockUserCode,
                VerificationUrl = TestConstants.DeviceVerificationURL,
                ExpiresIn = TestConstants.DeviceExpiresIn,
                Interval = interval
            };

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(deviceWithoutInterval, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }

        [Fact]
        public async Task TestPollForAuthorizationDisposesResponseMessageOnError()
        {
            var content = new TrackingStringContent("error");
            TraktClient client = ModuleTestUtility.GetClient(PollForAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.NotFound) { Content = content });
            client.Device = TestConstants.MockDevice;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.PollForAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktApiAuthenticationDeviceException>();

            content.IsDisposed.ShouldBeTrue();
        }

        private static void ValidateSuccessResponse(TraktResponse<TraktAuthorization> response, TraktClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktAuthorization auth = response.Content;
            auth.AccessToken.ShouldBe(TestConstants.MockAuthorization.AccessToken);
            auth.RefreshToken.ShouldBe(TestConstants.MockAuthorization.RefreshToken);
            auth.Scope.ShouldBe(TestConstants.MockAuthorization.Scope);
            auth.TokenType.ShouldBe(TestConstants.MockAuthorization.TokenType);
            

            auth.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(15));

            client.Authorization.ShouldNotBeNull();
            client.Authorization.ShouldBeSameAs(auth);
            client.Authorization.AccessToken.ShouldBe(auth.AccessToken);
            client.Authorization.RefreshToken.ShouldBe(auth.RefreshToken);
        }

        private static TraktDevice CreateDevice(uint interval, uint expiresIn) => new()
        {
            DeviceCode = TestConstants.MockDeviceCode,
            UserCode = TestConstants.MockUserCode,
            VerificationUrl = TestConstants.DeviceVerificationURL,
            ExpiresIn = expiresIn,
            Interval = interval
        };

        /// <summary>A stream that can only be read once, as the content of a response read from the network.</summary>
        private sealed class NonSeekableStream(byte[] buffer) : MemoryStream(buffer)
        {
            public override bool CanSeek => false;
        }

        private sealed class TrackingStringContent(string content) : StringContent(content)
        {
            public bool IsDisposed { get; private set; }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    IsDisposed = true;

                base.Dispose(disposing);
            }
        }
    }
}
