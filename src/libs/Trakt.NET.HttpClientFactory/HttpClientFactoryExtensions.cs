using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TraktNET
{
    /// <summary>
    /// Provides extension methods for <see cref="IServiceCollection" />, which register a <see cref="TraktClient" /> using
    /// <see cref="System.Net.Http.IHttpClientFactory" />.
    /// </summary>
    public static class HttpClientFactoryExtensions
    {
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
        /// <returns>A <see cref="IHttpClientBuilder" /> instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> or <paramref name="configuration" /> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown, if the configuration has no client ID, or if one of its values is invalid (e.g. a client ID with spaces).
        /// </exception>
        /// <remarks>
        /// The values are read from the keys "TraktNET:ClientID", "TraktNET:ClientSecret" and "TraktNET:UserAgent" in the
        /// configuration root. Only the client ID is required: without a client secret, the client can use the endpoints that
        /// don't need it, and without a user agent, it uses the default one. An empty or whitespace value is taken as missing.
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
        /// <returns>A <see cref="IHttpClientBuilder" /> instance.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if one of the values is invalid (e.g. an empty client ID).</exception>
        /// <remarks>
        /// Each resolved <see cref="TraktClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="TraktClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// </remarks>
        public static IHttpClientBuilder AddTraktClient(this IServiceCollection services, string clientID, string? clientSecret = null, string? userAgent = null)
        {
            ArgumentValidator.ThrowIfNull(services);

            // The values are validated when registering, instead of when the first client is resolved.
            // Each resolved client gets its own context (see AddTypedClient), so that its authorization isn't shared with the others.
            TraktContext.Validate(clientID, clientSecret, userAgent);

            return services.AddTraktHttpClient(Guid.NewGuid().ToString())
                .AddTypedClient(() => TraktContext.Create(clientID, clientSecret, userAgent));
        }

        private static string? GetOptionalValue(IConfiguration configuration, string key)
            => configuration[key] is string value && !string.IsNullOrWhiteSpace(value) ? value : null;

        private static IHttpClientBuilder AddTraktHttpClient(this IServiceCollection services, string httpClientName)
        {
            var baseAuthorizationUri = new Uri(Constants.Api.BaseAuthorizationURL);
            var baseUri = new Uri(Constants.Api.BaseURL);

            // The primary handlers decompress the responses and don't store cookies, like the handler of the default provider.
            Func<HttpMessageHandler> createHandler = HttpClientProvider.CreateHandler;

            services.AddHttpClient($"{httpClientName}_auth")
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseAuthorizationUri))
                .ConfigurePrimaryHttpMessageHandler(createHandler);

            return services.AddHttpClient(httpClientName)
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseUri))
                .ConfigurePrimaryHttpMessageHandler(createHandler);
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
