namespace TraktNET
{
    internal sealed class HttpClientFactoryProvider(IHttpClientFactory httpClientFactory, string httpClientName) : HttpClientProvider
    {
        /// <summary>The suffix of the name of the HTTP client for the requests to the authorization server.</summary>
        internal const string AuthNameSuffix = ".Auth";

        internal override HttpClient GetHttpClient(TraktContext context, bool baseAuthRequest)
            => httpClientFactory.CreateClient(baseAuthRequest ? httpClientName + AuthNameSuffix : httpClientName);
    }
}
