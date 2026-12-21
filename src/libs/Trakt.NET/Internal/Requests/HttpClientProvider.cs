using System.Net;
using System.Net.Http.Headers;

#if !NETSTANDARD2_0
using System.Net.Mime;
#endif

namespace TraktNET
{
    internal abstract class HttpClientProvider
    {
        internal abstract HttpClient GetHttpClient(TraktContext context, bool baseAuthRequest);

        internal static void ConfigureHttpClient(HttpClient httpClient, Uri baseAddress)
        {
            httpClient.BaseAddress = baseAddress;

#if NETSTANDARD2_0
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(Constants.MediaTypeNames.ApplicationJson));
#else
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
#endif
        }

        protected static HttpClient CreateHttpClient(HttpMessageHandler handler, TraktContext context, bool baseAuthRequest)
        {
            var httpClient = new HttpClient(handler, disposeHandler: false);
            ConfigureHttpClient(httpClient, !baseAuthRequest ? context.BaseUri : context.BaseAuthorizationUri);
            return httpClient;
        }

        // The handler decompresses the responses, which the Trakt API compresses when the request accepts it (the handler adds
        // the Accept-Encoding header): the large ones (e.g. the collection, the history, the watched shows) are several times smaller.
        // The handlers are shared by every client and user of the process: a cookie stored from the response of one user (e.g. a
        // load balancer cookie of Cloudflare) would be sent with the requests of all others. The Trakt API doesn't use cookies,
        // so they are disabled.
#if NET5_0_OR_GREATER
        /// <summary>Creates the message handler of the HTTP clients, which decompresses the responses and doesn't store cookies.</summary>
        internal static SocketsHttpHandler CreateHandler()
            // Recycle pooled connections periodically, so DNS changes are picked up by the long-lived shared handler.
            => new()
            {
                UseCookies = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                AutomaticDecompression = DecompressionMethods.All
            };
#else
        /// <summary>Creates the message handler of the HTTP clients, which decompresses the responses and doesn't store cookies.</summary>
        internal static HttpClientHandler CreateHandler()
            => new()
            {
                UseCookies = false,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
#endif
    }

    /// <summary>
    /// Default provider, owned by a single <see cref="TraktContext" />.
    /// <para>
    /// All instances share one static <see cref="HttpMessageHandler" />, which holds the connection pool, so sockets are reused
    /// across clients. The <see cref="HttpClient" /> instances themselves are cached per provider instance and are collected
    /// together with their context.
    /// </para>
    /// </summary>
    internal sealed class DefaultHttpClientProvider : HttpClientProvider
    {
        private static readonly HttpMessageHandler s_sharedHandler = CreateHandler();

        private HttpClient? _httpClient;
        private HttpClient? _authorizationHttpClient;

        internal override HttpClient GetHttpClient(TraktContext context, bool baseAuthRequest)
            => baseAuthRequest
                ? LazyInitializer.EnsureInitialized(ref _authorizationHttpClient, () => CreateHttpClient(s_sharedHandler, context, true))!
                : LazyInitializer.EnsureInitialized(ref _httpClient, () => CreateHttpClient(s_sharedHandler, context, false))!;
    }
}
