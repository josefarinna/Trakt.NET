#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#else
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
#endif

using System.Net;
using System.Runtime.CompilerServices;

namespace TraktNET
{
    public class HttpClientProviderTests
    {
        [Fact]
        public void TestDefaultHttpClientProviderReturnsSameClientForContext()
        {
            var context = TraktContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient first = context.GetHttpClient();
            HttpClient second = context.GetHttpClient();

            second.ShouldBeSameAs(first);
            first.BaseAddress.ShouldBe(context.BaseUri);
            first.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestDefaultHttpClientProviderReturnsSeparateAuthorizationClient()
        {
            var context = TraktContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient apiClient = context.GetHttpClient();
            HttpClient authorizationClient = context.GetHttpClient(baseAuthRequest: true);

            authorizationClient.ShouldNotBeSameAs(apiClient);
            authorizationClient.ShouldBeSameAs(context.GetHttpClient(baseAuthRequest: true));
            authorizationClient.BaseAddress.ShouldBe(context.BaseAuthorizationUri);
            authorizationClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestDefaultHttpClientProviderUsesSeparateClientsPerContext()
        {
            var context1 = TraktContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var context2 = TraktContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient client1 = context1.GetHttpClient();
            HttpClient client2 = context2.GetHttpClient();

            client2.ShouldNotBeSameAs(client1);
            client1.BaseAddress.ShouldBe(context1.BaseUri);
            client2.BaseAddress.ShouldBe(context2.BaseUri);
        }

        [Fact]
        public void TestDefaultHttpClientProviderDoesNotKeepContextAlive()
        {
            WeakReference contextReference = CreateContextAndUseHttpClient();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            contextReference.IsAlive.ShouldBeFalse();
        }

        [Fact]
        public void TestCreateHandlerDecompressesResponses()
        {
            using HttpMessageHandler handler = HttpClientProvider.CreateHandler();
            GetAutomaticDecompression(handler).ShouldBe(ExpectedDecompression);
        }

        // The handlers are shared by every client and user of the process, so they must not store and resend cookies.
        [Fact]
        public void TestCreateHandlerDoesNotUseCookies()
        {
            using HttpMessageHandler handler = HttpClientProvider.CreateHandler();
            GetUseCookies(handler).ShouldBeFalse();
        }

#if !TRAKT_NET_4XX_FRAMEWORK_TARGET
        [Fact]
        public void TestAddTraktClientPrimaryHandlersDecompressResponses()
        {
            var services = new ServiceCollection();
            string httpClientName = services.AddTraktClient(TestConstants.ClientID).Name;

            using ServiceProvider serviceProvider = services.BuildServiceProvider();
            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();

            GetAutomaticDecompression(GetPrimaryHandler(handlerFactory.CreateHandler(httpClientName))).ShouldBe(ExpectedDecompression);
            GetAutomaticDecompression(GetPrimaryHandler(handlerFactory.CreateHandler($"{httpClientName}_auth"))).ShouldBe(ExpectedDecompression);
        }

        [Fact]
        public void TestAddTraktClientPrimaryHandlersDoNotUseCookies()
        {
            var services = new ServiceCollection();
            string httpClientName = services.AddTraktClient(TestConstants.ClientID).Name;

            using ServiceProvider serviceProvider = services.BuildServiceProvider();
            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();

            GetUseCookies(GetPrimaryHandler(handlerFactory.CreateHandler(httpClientName))).ShouldBeFalse();
            GetUseCookies(GetPrimaryHandler(handlerFactory.CreateHandler($"{httpClientName}_auth"))).ShouldBeFalse();
        }

        private static HttpMessageHandler GetPrimaryHandler(HttpMessageHandler handler)
        {
            while (handler is DelegatingHandler delegatingHandler)
                handler = delegatingHandler.InnerHandler.ShouldNotBeNull();

            return handler;
        }

        [Fact]
        public void TestAddTraktClientCreatesIsolatedContextPerResolvedClient()
        {
            var services = new ServiceCollection();
            services.AddTraktClient(TestConstants.ClientID, TestConstants.ClientSecret, "CustomAgent/1.0");

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            TraktClient client1 = serviceProvider.GetRequiredService<TraktClient>();
            TraktClient client2 = serviceProvider.GetRequiredService<TraktClient>();

            client1.ShouldNotBeSameAs(client2);
            client1.Context.ShouldNotBeSameAs(client2.Context);
            client1.AntiForgeryToken.ShouldNotBe(client2.AntiForgeryToken);

            var auth1 = TraktAuthorization.CreateWith("token-user-1");
            var device1 = new TraktDevice { DeviceCode = "device-user-1" };

            client1.Authorization = auth1;
            client1.CodeVerifier = "verifier-user-1";
            client1.OAuthAuthorizationCode = "code-user-1";
            client1.Device = device1;
            client1.IgnoreOAuthIfOptional = true;

            client2.Authorization.ShouldBeNull();
            client2.CodeVerifier.ShouldBeNull();
            client2.OAuthAuthorizationCode.ShouldBeNull();
            client2.Device.ShouldNotBeSameAs(device1);
            client2.IgnoreOAuthIfOptional.ShouldBeFalse();
            client2.UserAgent.ShouldBe("CustomAgent/1.0");
        }

        [Fact]
        public void TestAddTraktClientConfiguresBaseAddressAndAcceptHeader()
        {
            var services = new ServiceCollection();
            services.AddTraktClient(TestConstants.ClientID, TestConstants.ClientSecret);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            TraktClient client = serviceProvider.GetRequiredService<TraktClient>();

            HttpClient apiHttpClient = client.Context.GetHttpClient();
            apiHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            apiHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");

            HttpClient authHttpClient = client.Context.GetHttpClient(baseAuthRequest: true);
            authHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseAuthorizationURL));
            authHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestAddTraktClientWithConfigurationCreatesIsolatedContextAndHeaders()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["TraktNET:ClientID"] = TestConstants.ClientID,
                    ["TraktNET:ClientSecret"] = TestConstants.ClientSecret
                })
                .Build();

            var services = new ServiceCollection();
            services.AddTraktClient(configuration);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            TraktClient client1 = serviceProvider.GetRequiredService<TraktClient>();
            TraktClient client2 = serviceProvider.GetRequiredService<TraktClient>();

            client1.Context.ShouldNotBeSameAs(client2.Context);
            client1.ClientID.ShouldBe(TestConstants.ClientID);
            client1.ClientSecret.ShouldBe(TestConstants.ClientSecret);

            HttpClient apiHttpClient = client1.Context.GetHttpClient();
            apiHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            apiHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestAddTraktClientWithConfigurationWithoutClientIDThrowsArgumentException()
        {
            IConfiguration configuration = new ConfigurationBuilder().Build();

            var services = new ServiceCollection();

            Should.Throw<ArgumentException>(() => services.AddTraktClient(configuration))
                .Message.ShouldContain("TraktNET:ClientID");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void TestAddTraktClientWithConfigurationWithoutClientSecret(string? clientSecret)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["TraktNET:ClientID"] = TestConstants.ClientID,
                    ["TraktNET:ClientSecret"] = clientSecret
                })
                .Build();

            var services = new ServiceCollection();
            services.AddTraktClient(configuration);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            TraktClient client = serviceProvider.GetRequiredService<TraktClient>();
            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBeNull();
            client.UserAgent.ShouldBe(Constants.Request.UserAgent);
        }

        [Fact]
        public void TestAddTraktClientWithConfigurationWithUserAgent()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["TraktNET:ClientID"] = TestConstants.ClientID,
                    ["TraktNET:UserAgent"] = "CustomAgent/1.0"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddTraktClient(configuration);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            serviceProvider.GetRequiredService<TraktClient>().UserAgent.ShouldBe("CustomAgent/1.0");
        }

        [Fact]
        public void TestAddTraktClientWithoutClientSecret()
        {
            var services = new ServiceCollection();
            services.AddTraktClient(TestConstants.ClientID);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            TraktClient client = serviceProvider.GetRequiredService<TraktClient>();
            client.ClientID.ShouldBe(TestConstants.ClientID);
            client.ClientSecret.ShouldBeNull();
            client.UserAgent.ShouldBe(Constants.Request.UserAgent);
        }

        // The values are validated when registering, not when the first client is resolved.
        [Theory]
        [InlineData("", null, null)]
        [InlineData("client id", null, null)]
        [InlineData(TestConstants.ClientID, "", null)]
        [InlineData(TestConstants.ClientID, "client secret", null)]
        [InlineData(TestConstants.ClientID, null, "CustomAgent/1.0 (unclosed comment")]
        public void TestAddTraktClientThrowsArgumentException(string clientID, string? clientSecret, string? userAgent)
        {
            var services = new ServiceCollection();

            Should.Throw<ArgumentException>(() => services.AddTraktClient(clientID, clientSecret, userAgent));
            services.ShouldBeEmpty();
        }

        [Fact]
        public void TestAddTraktClientThrowsArgumentNullException()
        {
            IConfiguration configuration = new ConfigurationBuilder().Build();

            Should.Throw<ArgumentNullException>(() => HttpClientFactoryExtensions.AddTraktClient(null!, TestConstants.ClientID));
            Should.Throw<ArgumentNullException>(() => HttpClientFactoryExtensions.AddTraktClient(null!, configuration));
            Should.Throw<ArgumentNullException>(() => new ServiceCollection().AddTraktClient((IConfiguration)null!));
        }
#endif

#if NET5_0_OR_GREATER
        private const DecompressionMethods ExpectedDecompression = DecompressionMethods.All;

        private static DecompressionMethods GetAutomaticDecompression(HttpMessageHandler handler)
            => handler.ShouldBeOfType<SocketsHttpHandler>().AutomaticDecompression;

        private static bool GetUseCookies(HttpMessageHandler handler)
            => handler.ShouldBeOfType<SocketsHttpHandler>().UseCookies;
#else
        private const DecompressionMethods ExpectedDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

        private static DecompressionMethods GetAutomaticDecompression(HttpMessageHandler handler)
            => handler.ShouldBeOfType<HttpClientHandler>().AutomaticDecompression;

        private static bool GetUseCookies(HttpMessageHandler handler)
            => handler.ShouldBeOfType<HttpClientHandler>().UseCookies;
#endif

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateContextAndUseHttpClient()
        {
            var context = TraktContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            _ = context.GetHttpClient();
            _ = context.GetHttpClient(baseAuthRequest: true);
            return new WeakReference(context);
        }
    }
}