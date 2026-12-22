using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;

namespace TraktNET
{
    /// <summary>
    /// Provides extension methods for <see cref="IServiceCollection" />, which register a <see cref="TraktClient" /> using
    /// <see cref="System.Net.Http.IHttpClientFactory" />.
    /// </summary>
    public static class HttpClientFactoryExtensions
    {
        /// <summary>The name of the HTTP client, which the registered <see cref="TraktClient" /> instances use for the API requests.</summary>
        public const string HttpClientName = "TraktNET";

        /// <summary>
        /// The name of the HTTP client, which the registered <see cref="TraktClient" /> instances use for the requests to the
        /// authorization server (<see cref="TraktClient.Auth" />).
        /// <para>
        /// Don't configure this client directly: after all configurations, its options are replaced by those of the client
        /// <see cref="HttpClientName" />, so what is configured for this name is discarded. Configure <see cref="HttpClientName" />
        /// (e.g. with the builder that <c>AddTraktClient</c> returns) instead: both clients get it, except for the base address,
        /// which is always the one of the authorization server.
        /// </para>
        /// </summary>
        public const string AuthHttpClientName = HttpClientName + HttpClientFactoryProvider.AuthNameSuffix;

        private const string ConfigurationKeyClientID = "TraktNET:ClientID";
        private const string ConfigurationKeyClientSecret = "TraktNET:ClientSecret";
        private const string ConfigurationKeyUserAgent = "TraktNET:UserAgent";

        /// <summary>
        /// Adds an <see cref="HttpClient" /> instance to the <paramref name="services" /> collection.
        /// Also adds an <see cref="TraktClient" /> instance to the <paramref name="services" /> collection, which uses the
        /// added <see cref="HttpClient" /> instance via <see cref="IHttpClientFactory" />.
        /// The added <see cref="TraktClient" /> instance can than be used via dependency injection.
        /// <para />
        /// <example>
        /// Adding a Trakt client:
        /// <code>
        /// builder.Services.AddTraktClient(builder.Configuration);
        /// </code>
        /// This can than be used with:
        /// <code>
        /// public class ExampleController
        /// {
        ///     private readonly TraktClient _client;
        ///     public ExampleController(TraktClient client)
        ///     {
        ///         _client = client;
        ///     }
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="services">The services collection to which the <see cref="TraktClient" /> is added.</param>
        /// <param name="configuration">
        /// An <see cref="IConfiguration" /> instance which is used to get the values for the <see cref="TraktClient.ClientID" />,
        /// <see cref="TraktClient.ClientSecret" /> and <see cref="TraktClient.UserAgent" /> values.
        /// </param>
        /// <returns>The <see cref="IHttpClientBuilder" /> of the HTTP client named <see cref="HttpClientName" />.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> or <paramref name="configuration" /> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown, if the configuration has no client ID, or if one of its values is invalid (e.g. a client ID with spaces).
        /// </exception>
        /// <remarks>
        /// The values are read from the keys "TraktNET:ClientID", "TraktNET:ClientSecret" and "TraktNET:UserAgent" in the
        /// configuration root. Only the client ID is required: without a client secret, the client can use the endpoints that
        /// don't need it, and without a user agent, it uses the default one. An empty or whitespace value is taken as missing.
        /// <para />
        /// The HTTP clients are configured as described in
        /// <see cref="AddTraktClient(IServiceCollection, string, string?, string?)" />.
        /// <para />
        /// Each resolved <see cref="TraktClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="TraktClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// </remarks>
        public static IHttpClientBuilder AddTraktClient(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentValidator.ThrowIfNull(services);
            ArgumentValidator.ThrowIfNull(configuration);

            string clientID = GetOptionalValue(configuration, ConfigurationKeyClientID)
                ?? throw new ArgumentException($"the configuration has no value for the key \"{ConfigurationKeyClientID}\"", nameof(configuration));

            string? clientSecret = GetOptionalValue(configuration, ConfigurationKeyClientSecret);
            string? userAgent = GetOptionalValue(configuration, ConfigurationKeyUserAgent);

            return services.AddTraktClient(clientID, clientSecret, userAgent);
        }

        /// <summary>
        /// Adds an <see cref="HttpClient" /> instance to the <paramref name="services" /> collection.
        /// Also adds an <see cref="TraktClient" /> instance to the <paramref name="services" /> collection, which uses the
        /// added <see cref="HttpClient" /> instance via <see cref="IHttpClientFactory" />.
        /// The added <see cref="TraktClient" /> instance can than be used via dependency injection.
        /// <para />
        /// <example>
        /// Adding a Trakt client:
        /// <code>
        /// builder.Services.AddTraktClient("YourClientID", "YourClientSecret");
        /// </code>
        /// This can than be used with:
        /// <code>
        /// public class ExampleController
        /// {
        ///     private readonly TraktClient _client;
        ///     public ExampleController(TraktClient client)
        ///     {
        ///         _client = client;
        ///     }
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="services">The services collection to which the <see cref="TraktClient" /> is added.</param>
        /// <param name="clientID">The value for the <see cref="TraktClient.ClientID" />.</param>
        /// <param name="clientSecret">The optional value for the <see cref="TraktClient.ClientSecret" />.</param>
        /// <param name="userAgent">The optional value for the <see cref="TraktClient.UserAgent" />.</param>
        /// <returns>The <see cref="IHttpClientBuilder" /> of the HTTP client named <see cref="HttpClientName" />.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if one of the values is invalid (e.g. an empty client ID).</exception>
        /// <remarks>
        /// Each resolved <see cref="TraktClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="TraktClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// <para>
        /// The API requests use the HTTP client named <see cref="HttpClientName" />, and the requests to the authorization server
        /// (<see cref="TraktClient.Auth" />) a second named client, <see cref="AuthHttpClientName" />. The second client takes the
        /// configuration of the returned builder (e.g. a timeout, resilience or delegating handlers), except for its base address,
        /// which is always the one of the authorization server. Its options are copied from <see cref="HttpClientName" /> after all
        /// configurations, so configure that client, not this one: a configuration of <see cref="AuthHttpClientName" /> itself is
        /// discarded.
        /// </para>
        /// <para>
        /// The primary message handlers of both clients don't store cookies, because the factory shares them between all resolved
        /// <see cref="TraktClient" /> instances, and so between users.
        /// </para>
        /// </remarks>
        public static IHttpClientBuilder AddTraktClient(this IServiceCollection services, string clientID, string? clientSecret = null, string? userAgent = null)
        {
            ArgumentValidator.ThrowIfNull(services);

            // The values are validated when registering, instead of when the first client is resolved.
            // Each resolved client gets its own context (see AddTypedClient), so that its authorization isn't shared with the others.
            TraktContext.Validate(clientID, clientSecret, userAgent);

            return services.AddTraktHttpClient().AddTypedClient(() => TraktContext.Create(clientID, clientSecret, userAgent));
        }

        private static string? GetOptionalValue(IConfiguration configuration, string key)
            => configuration[key] is string value && !string.IsNullOrWhiteSpace(value) ? value : null;

        private static IHttpClientBuilder AddTraktHttpClient(this IServiceCollection services)
        {
            var baseUri = new Uri(Constants.Api.BaseURL);

            // The requests to the authorization server use a second client. Its options are replaced by those of the first client
            // after all configurations, i.e. also what is added to the returned builder and the defaults of all clients
            // (ConfigureHttpClientDefaults), even when they are added later, and then its base address is set. The options are
            // cleared first, so nothing is applied twice, also when AddTraktClient is called again.
            services.AddHttpClient(AuthHttpClientName);

            services.AddOptions<HttpClientFactoryOptions>(AuthHttpClientName)
                .PostConfigure<IServiceProvider>(CopyHttpClientOptions);

            // The primary handlers decompress the responses and don't store cookies, like the handler of the default provider:
            // the factory shares them between all clients of the same name.
            Func<HttpMessageHandler> createHandler = HttpClientProvider.CreateHandler;

            return services.AddHttpClient(HttpClientName)
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseUri))
                .ConfigurePrimaryHttpMessageHandler(createHandler);
        }

        private static void SetAuthorizationBaseAddress(HttpClient httpClient)
            => httpClient.BaseAddress = new Uri(Constants.Api.BaseAuthorizationURL);

        // Replaces the options of the authorization client by those of the first client, after all their configurations.
        // The options monitor is resolved here, not injected: it depends on this configuration, so injecting it would be circular.
        private static void CopyHttpClientOptions(HttpClientFactoryOptions options, IServiceProvider serviceProvider)
        {
            HttpClientFactoryOptions httpClientOptions = serviceProvider.GetRequiredService<IOptionsMonitor<HttpClientFactoryOptions>>().Get(HttpClientName);

            options.HandlerLifetime = httpClientOptions.HandlerLifetime;
            options.ShouldRedactHeaderValue = httpClientOptions.ShouldRedactHeaderValue;
            options.SuppressHandlerScope = httpClientOptions.SuppressHandlerScope;

            // The defaults of all clients are already in the options of the first client: they would be applied twice.
            options.HttpClientActions.Clear();
            options.HttpMessageHandlerBuilderActions.Clear();

            foreach (Action<HttpClient> action in httpClientOptions.HttpClientActions)
                options.HttpClientActions.Add(action);

            foreach (Action<HttpMessageHandlerBuilder> action in httpClientOptions.HttpMessageHandlerBuilderActions)
                options.HttpMessageHandlerBuilderActions.Add(action);

            // Last, so that the copied configuration doesn't replace the base address of the authorization server.
            options.HttpClientActions.Add(SetAuthorizationBaseAddress);
        }

        private static IHttpClientBuilder AddTypedClient(this IHttpClientBuilder httpClientBuilder, Func<TraktContext> contextFactory)
        {
            string httpClientName = httpClientBuilder.Name;

            httpClientBuilder.Services.AddTransient(serviceProvider =>
            {
                IHttpClientFactory httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
                TraktContext context = contextFactory();
                context.HttpClientProvider = new HttpClientFactoryProvider(httpClientFactory, httpClientName);
                return new TraktClient(context);
            });

            return httpClientBuilder;
        }
    }
}
