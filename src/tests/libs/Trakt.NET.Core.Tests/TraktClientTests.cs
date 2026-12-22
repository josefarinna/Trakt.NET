using System.Net;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET
{
    public class TraktClientTests
    {
        [Fact]
        public void TestTraktClientWithClientIDAndSecret()
        {
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public void TestTraktClientWithUserAgent()
        {
            const string customUserAgent = "CustomUserAgent/1.0";
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret, customUserAgent);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldBe(customUserAgent);
        }

        [Fact]
        public void TestTraktClientCreate()
        {
            var client = TraktClient.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldNotBeNullOrEmpty();
        }

        [Fact]
        public void TestTraktClientCreateWithUserAgent()
        {
            const string customUserAgent = "CustomUserAgent/1.0";
            var client = TraktClient.Create(TestConstants.ClientID, TestConstants.ClientSecret, customUserAgent);

            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client.UserAgent.ShouldBe(customUserAgent);
        }

        [Fact]
        public void TestTraktClientThrowsArgumentNullExceptionWhenContextIsNull()
        {
            Action act = () => _ = new TraktClient(null!);
            act.ShouldThrow<ArgumentNullException>();
        }

        [Fact]
        public void TestTraktClientProperties()
        {
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.ClientID = "newClientID";
            client.ClientID.ShouldBe("newClientID");

            client.ClientSecret = "newClientSecret";
            client.ClientSecret.ShouldBe("newClientSecret");

            client.OAuthAuthorizationCode = "authCode123";
            client.OAuthAuthorizationCode.ShouldBe("authCode123");

            var authorization = new TraktAuthorization { AccessToken = "accessToken" };
            client.Authorization = authorization;
            client.Authorization.ShouldBe(authorization);

            var device = new TraktDevice { DeviceCode = "deviceCode" };
            client.Device = device;
            client.Device.ShouldBe(device);

            client.AntiForgeryToken.ShouldNotBeNullOrEmpty();

            client.IgnoreOAuthIfOptional = true;
            client.IgnoreOAuthIfOptional.ShouldBeTrue();

            client.UserAgent = "NewUserAgent/2.0";
            client.UserAgent.ShouldBe("NewUserAgent/2.0");

            var customHttpClientProvider = new DefaultHttpClientProvider();
            client.HttpClientProvider = customHttpClientProvider;
            client.HttpClientProvider.ShouldBe(customHttpClientProvider);
        }

        [Theory]
        [InlineData("MyApp/1.0 (Windows NT 10.0; Win64; x64)")]
        [InlineData("MyApp/1.0 Trakt.NET/2.3.0")]
        [InlineData("MyApp")]
        public void TestTraktClientUserAgentWithSpaces(string userAgent)
        {
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret, userAgent);
            client.UserAgent.ShouldBe(userAgent);

            client.UserAgent = Constants.Request.UserAgent;
            client.UserAgent = userAgent;
            client.UserAgent.ShouldBe(userAgent);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("MyApp/1.0 (unclosed comment")]
        [InlineData("MyApp/1.0/2.0")]
        [InlineData("MyApp@1.0")]
        public void TestTraktClientUserAgentThrowsArgumentException(string userAgent)
        {
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret);

            Should.Throw<ArgumentException>(() => client.UserAgent = userAgent);
            client.UserAgent.ShouldBe(Constants.Request.UserAgent);
        }

        // The constructor rejects the same values as the setter: only null uses the default user agent.
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("MyApp/1.0 (unclosed comment")]
        public void TestTraktClientWithInvalidUserAgentThrowsArgumentException(string userAgent)
        {
            Should.Throw<ArgumentException>(() => new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret, userAgent));
            Should.Throw<ArgumentException>(() => TraktClient.Create(TestConstants.ClientID, TestConstants.ClientSecret, userAgent));
            Should.Throw<ArgumentException>(() => TraktContext.Validate(TestConstants.ClientID, TestConstants.ClientSecret, userAgent));
        }

        [Fact]
        public void TestTraktClientWithoutUserAgentUsesDefault()
        {
            new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret, null).UserAgent.ShouldBe(Constants.Request.UserAgent);
            Should.NotThrow(() => TraktContext.Validate(TestConstants.ClientID, TestConstants.ClientSecret, null));
        }

        // The user agent is sent with the parser that validates it, so a valid value never fails in a request.
        [Fact]
        public async Task TestTraktClientSendsUserAgentWithSpaces()
        {
            const string userAgent = "MyApp/1.0 (Windows NT 10.0; Win64; x64)";
            string? sentUserAgent = null;

            TraktClient client = ModuleTestUtility.GetClient("genres/movies", request =>
            {
                sentUserAgent = request.Headers.UserAgent.ToString();
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[]") };
            });

            client.UserAgent = userAgent;

            TraktListResponse<TraktGenre> response = await client.Genres.GetMovieGenresAsync(cancellationToken: TestContext.Current.CancellationToken);

            response.IsSuccess.ShouldBeTrue();
            sentUserAgent.ShouldBe(userAgent);
        }

        [Fact]
        public void TestTraktClientModules()
        {
            var client = new TraktClient(TestConstants.ClientID, TestConstants.ClientSecret);

            client.Auth.ShouldNotBeNull();
            client.Awards.ShouldNotBeNull();
            client.Calendar.ShouldNotBeNull();
            client.Certifications.ShouldNotBeNull();
            client.Checkins.ShouldNotBeNull();
            client.Comments.ShouldNotBeNull();
            client.Countries.ShouldNotBeNull();
            client.Episodes.ShouldNotBeNull();
            client.Genres.ShouldNotBeNull();
            client.Languages.ShouldNotBeNull();
            client.Lists.ShouldNotBeNull();
            client.Media.ShouldNotBeNull();
            client.Movies.ShouldNotBeNull();
            client.Networks.ShouldNotBeNull();
            client.Notes.ShouldNotBeNull();
            client.People.ShouldNotBeNull();
            client.Recommendations.ShouldNotBeNull();
            client.Scrobble.ShouldNotBeNull();
            client.Search.ShouldNotBeNull();
            client.Seasons.ShouldNotBeNull();
            client.Shows.ShouldNotBeNull();
            client.SmartLists.ShouldNotBeNull();
            client.Sync.ShouldNotBeNull();
            client.Team.ShouldNotBeNull();
            client.Users.ShouldNotBeNull();
            client.Watchnow.ShouldNotBeNull();
            client.Younify.ShouldNotBeNull();
        }
    }
}
