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
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState();

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithSignupTrue()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(true);

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken, true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithForceLoginPromptTrue()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(forceLoginPrompt: true);

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(TestConstants.ClientID, TestConstants.RedirectURI, client.AntiForgeryToken, null, true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithClientID()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID);

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, TestConstants.RedirectURI, client.AntiForgeryToken);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithClientIDAndRedirectUri()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, CustomRedirectUri);

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, client.AntiForgeryToken);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public async Task TestCreateAuthorizationUrlWithDefaultStateWithAllParameters()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string previousState = client.AntiForgeryToken;

            string createdUrl = client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, CustomRedirectUri, true, true);

            // Each URL gets a new state, which the client keeps to check the redirect.
            client.AntiForgeryToken.ShouldNotBe(previousState);
            string encodedUrl = await TestUtility.BuildEncodedAuthorizeUrl(CustomClientID, CustomRedirectUri, client.AntiForgeryToken, true, true);
            createdUrl.ShouldNotBeNullOrEmpty();
            createdUrl.ShouldBe(encodedUrl);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateArgumentExceptions()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");

            Action act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(clientID: default!);
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(string.Empty);
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState("client id");
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, "redirect uri");
            act.ShouldThrow<ArgumentException>();
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateGeneratesRandomState()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            string initialState = client.AntiForgeryToken;

            client.Auth.CreateAuthorizationUrlWithDefaultState();
            string firstState = client.AntiForgeryToken;

            client.Auth.CreateAuthorizationUrlWithDefaultState();
            string secondState = client.AntiForgeryToken;

            // 32 random bytes, Base64url encoded without padding.
            foreach (string state in new[] { initialState, firstState, secondState })
            {
                state.Length.ShouldBe(43);
                state.ShouldMatch("^[A-Za-z0-9_-]+$");
            }

            firstState.ShouldNotBe(initialState);
            secondState.ShouldNotBe(firstState);
        }

        [Fact]
        public void TestCreateAuthorizationUrlWithDefaultStateThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RequestUri, "{}");
            client.Auth.CreateAuthorizationUrlWithDefaultState();
            string state = client.AntiForgeryToken;

            Action act = () => client.Auth.CreateAuthorizationUrlWithDefaultState("client id", CustomRedirectUri);
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultState(CustomClientID, "redirect uri");
            act.ShouldThrow<ArgumentException>();

            act = () => client.Auth.CreateAuthorizationUrlWithDefaultStateAndPkce(null!);
            act.ShouldThrow<ArgumentNullException>();

            // The state of the last created URL is kept: an invalid argument doesn't replace it.
            client.AntiForgeryToken.ShouldBe(state);
        }
    }
}