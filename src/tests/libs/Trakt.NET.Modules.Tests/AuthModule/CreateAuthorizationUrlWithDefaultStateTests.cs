namespace TraktNET.AuthModule
{
    public sealed class CreateAuthorizationUrlWithDefaultStateTests
    {
        private const string CustomClientID = "custom_client_id";
        private const string CustomRedirectUri = "https://example.com/redirect";
        private const string RequestUri = "request_uri";

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultState()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState();
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithSignupTrue()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken, true);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithForceLoginPromptTrue()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken, null, true);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(forceLoginPrompt: true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithClientID()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, TestConstants.RedirectURI, client.AntiForgeryToken);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithClientIDAndRedirectUri()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, client.AntiForgeryToken);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, CustomRedirectUri);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithAllParameters()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, client.AntiForgeryToken, true, true);

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, CustomRedirectUri, true, true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateArgumentExceptions()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            Action act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(clientId: default!);
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(string.Empty);
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState("client id");
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, "redirect uri");
            act.ShouldThrow<ArgumentException>();
        }
    }
}
