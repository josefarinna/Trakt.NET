using System.Net;
using System.Net.Http.Headers;

namespace TraktNET
{
    /// <summary>
    /// Base class for all Trakt.NET API exceptions.
    /// <para>
    /// Contains the status code, the reason phrase, the headers and the content of the response, and the URI and method of the
    /// request. The request message is not kept, as it can hold secrets (see <see cref="RequestUri" />).
    /// </para>
    /// </summary>
    public partial class TraktApiException : TraktException
    {
        /// <summary>Response HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>The server's reason phrase.</summary>
        public string ReasonPhrase { get; }

        /// <summary>Request HTTP method.</summary>
        public HttpMethod HttpMethod { get; }

        /// <summary><see cref="Uri"/> used to send the request.</summary>
        /// <remarks>
        /// The request message itself is not kept: its headers and content hold the access token, the client secret, the refresh
        /// token, the authorization code or the code verifier, which would be exposed by the exception (e.g. in logs that serialize
        /// its properties).
        /// </remarks>
        public Uri RequestUri { get; }

        /// <summary>HTTP response content as string.</summary>
        public string ResponseContent { get; }

        /// <summary>HTTP response headers.</summary>
        public HttpResponseHeaders Headers { get; }

        /// <summary>HTTP response content headers.</summary>
        public HttpContentHeaders ContentHeaders { get; }
    }
}
