using System.Net;

namespace TraktNET.AuthModule
{
    public sealed class RefreshAuthorizationTests
    {
        private const string RefreshAuthorizationUri = "oauth/token";

        private const string RequestContent =
            """{"refresh_token":"mockRefreshToken","client_id":"traktClientID","client_secret":"traktClientSecret","redirect_uri":"urn:ietf:wg:oauth:2.0:oob","grant_type":"refresh_token"}""";

        [Fact]
        public async Task TestRefreshAuthorization()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            authorizationJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithToken()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.RefreshAuthorizationAsync(
                TestConstants.MockAuthorization.RefreshToken!,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithTokenAndClientID()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.RefreshAuthorizationAsync(
                TestConstants.MockAuthorization.RefreshToken!,
                TestConstants.ClientID,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithAllParameters()
        {
            string authorizationJson = TestUtility.SerializeObject(TestConstants.MockAuthorization);
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, RefreshAuthorizationUri, RequestContent, authorizationJson);

            TraktResponse<TraktAuthorization> response = await client.Auth.RefreshAuthorizationAsync(
                TestConstants.MockAuthorization.RefreshToken!,
                TestConstants.ClientID,
                TestConstants.ClientSecret,
                TestConstants.RedirectURI,
                TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized, typeof(TraktApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiAuthenticationOAuthException))]
        [InlineData(HttpStatusCode.BadRequest, typeof(TraktApiAuthenticationOAuthException))]
        public async Task TestRefreshAuthorizationThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri, statusCode, true);

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        [Fact]
        public async Task TestRefreshAuthorizationWithAuthorizationNullThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAuthorizationUri);
            client.Authorization = null;

            Func<Task<TraktResponse<TraktAuthorization>>> act = () => client.Auth.RefreshAuthorizationAsync(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();
        }

        private static void ValidateResponse(TraktResponse<TraktAuthorization> response, TraktClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktAuthorization responseAuth = response.Content;
            responseAuth.AccessToken.ShouldBe(TestConstants.MockAuthorization.AccessToken);
            responseAuth.RefreshToken.ShouldBe(TestConstants.MockAuthorization.RefreshToken);

            responseAuth.CreatedAtDateTime.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));

            client.Authorization.ShouldNotBeNull();
            client.Authorization.AccessToken.ShouldBe(responseAuth.AccessToken);
            client.Authorization.CreatedAt.ShouldBe(responseAuth.CreatedAt);
        }
    }
}
