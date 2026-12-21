using System.Net;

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
            exception.ReasonPhrase.ShouldBe("Device authorization polling timed out.");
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
