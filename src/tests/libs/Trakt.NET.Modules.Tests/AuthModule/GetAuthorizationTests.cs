using System.Net;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.AuthModule
{
    public sealed class GetAuthorizationTests
    {
        private const string GetAuthorizationUri = "oauth/token";
        private const string MockAuthCode = "mockAuthCode";

        private const string ClassicRequestContent =
            """{"code":"mockAuthCode","client_id":"traktClientID","client_secret":"traktClientSecret","redirect_uri":"urn:ietf:wg:oauth:2.0:oob","grant_type":"authorization_code"}""";

        private const string PkceRequestContent =
            """{"code":"mockAuthCode","code_verifier":"dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk","client_id":"traktClientID","client_secret":"traktClientSecret","redirect_uri":"urn:ietf:wg:oauth:2.0:oob","grant_type":"authorization_code"}""";

        private const string PkceWithoutClientSecretRequestContent =
            """{"code":"mockAuthCode","code_verifier":"dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk","client_id":"traktClientID","redirect_uri":"urn:ietf:wg:oauth:2.0:oob","grant_type":"authorization_code"}""";

        [Fact]
        public async Task TestGetAuthorization()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);
            client.OAuthAuthorizationCode = MockAuthCode;

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithCode()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithCodeAndClientID()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, TestConstants.ClientID, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithCodeClientIDAndClientSecret()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(
                MockAuthCode,
                TestConstants.ClientID,
                TestConstants.ClientSecret,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithCodeClientIDAndClientSecretWithoutContextClientSecret()
        {
            // The explicitly given client secret must be used, not the (missing) one of the context.
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);
            client.ClientSecret = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(
                MockAuthCode,
                TestConstants.ClientID,
                TestConstants.ClientSecret,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("client secret with spaces")]
        public async Task TestGetAuthorizationWithCodeClientIDAndClientSecretThrowsOnInvalidClientSecret(string? clientSecret)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, "{}", null, null, null, null, true);

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(
                MockAuthCode,
                TestConstants.ClientID,
                clientSecret!,
                TestContext.Current.CancellationToken);

            await act.ShouldThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task TestGetAuthorizationWithAllParameters()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(
                MockAuthCode,
                TestConstants.ClientID,
                TestConstants.ClientSecret,
                TestConstants.RedirectURI,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithPkce()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(PkceRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationWithPkceAsync(
                MockAuthCode,
                "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk",
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationWithPkceAllParameters()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(PkceWithoutClientSecretRequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationWithPkceAsync(
                MockAuthCode,
                "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk",
                TestConstants.ClientID,
                null,
                TestConstants.RedirectURI,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGetAuthorizationUsingContextCodeVerifier()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(PkceRequestContent, authorizationJson);
            client.OAuthAuthorizationCode = MockAuthCode;
            client.CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
            client.CodeVerifier.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetAuthorizationWithPkceClearsContextCodeVerifier()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(PkceRequestContent, authorizationJson);
            client.CodeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationWithPkceAsync(
                MockAuthCode,
                "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk",
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
            client.CodeVerifier.ShouldBeNull();
        }

        [Fact]
        public async Task TestGetAuthorizationWithCodeIgnoresContextCodeVerifier()
        {
            const string codeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);
            client.CodeVerifier = codeVerifier;

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
            client.CodeVerifier.ShouldBe(codeVerifier);
        }

        [Fact]
        public async Task TestGetAuthorizationAssignsContextAuthorization()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = GetClient(ClassicRequestContent, authorizationJson);
            client.Authorization = null;

            TraktResponse<TraktAuthorization> response = await client.Auth.GetAuthorizationAsync(MockAuthCode, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
            client.Authorization.ShouldBeSameAs(response.Content);
        }

        [Fact]
        public async Task TestGetAuthorizationFailureKeepsContextCodeVerifier()
        {
            const string codeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk";

            TraktClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, HttpStatusCode.BadRequest, true);
            client.OAuthAuthorizationCode = MockAuthCode;
            client.CodeVerifier = codeVerifier;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktApiAuthenticationOAuthException>();

            client.CodeVerifier.ShouldBe(codeVerifier);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized, typeof(TraktApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.BadRequest, typeof(TraktApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.InternalServerError, typeof(TraktApiServerException))]
        public async Task TestGetAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri, statusCode, true);
            client.OAuthAuthorizationCode = MockAuthCode;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestGetAuthorizationDisposesResponseMessageOnError()
        {
            var content = new TrackingStringContent("error");
            TraktClient client = ModuleTestUtility.GetClient(GetAuthorizationUri,
                _ => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = content });
            client.OAuthAuthorizationCode = MockAuthCode;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.GetAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktApiAuthenticationOAuthException>();

            content.IsDisposed.ShouldBeTrue();
        }

        private static TraktClient GetClient(string requestContent, string authorizationJson)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetAuthorizationUri, requestContent, authorizationJson);
            return client;
        }

        private static void ValidateResponse(TraktResponse<TraktAuthorization> response, TraktClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktAuthorization responseAuth = response.Content;
            responseAuth.AccessToken.ShouldBe(TestConstants.MockAuthorization.AccessToken);
            responseAuth.TokenType.ShouldBe(TestConstants.MockAuthorization.TokenType);
            responseAuth.RefreshToken.ShouldBe(TestConstants.MockAuthorization.RefreshToken);
            responseAuth.Scope.ShouldBe(TestConstants.MockAuthorization.Scope);
            responseAuth.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));

            client.Authorization.ShouldNotBeNull();
            client.Authorization.AccessToken.ShouldBe(responseAuth.AccessToken);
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
