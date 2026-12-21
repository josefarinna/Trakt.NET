using System.Net;
using System.Text;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.Exceptions
{
    internal static class ExceptionsTestUtility
    {
        internal const string TestUri = "tests/exceptions/mock";
        internal const string TestResponseContent = "response content";

        // A reason phrase of the server, which differs from the descriptions of the errors, so that the exceptions show which one they keep.
        internal const string TestReasonPhrase = "Mock Reason Phrase";

        internal static Task<ExceptionParameters> CreateMockExceptionParametersAsync(HttpStatusCode statusCode, HttpMethod httpMethod,
            string? objectID = null, uint? seasonNumber = null, uint? episodeNumber = null)
        {
            var requestMessage = new MockRequest(httpMethod, new Uri(TestUri, UriKind.Relative),
                                                 objectID ?? string.Empty, seasonNumber ?? 0, episodeNumber ?? 0);

            var responseMessage = new HttpResponseMessage
            {
                StatusCode = statusCode,
                ReasonPhrase = TestReasonPhrase,
                Content = new StringContent(TestResponseContent, Encoding.UTF8)
            };

            var traktHeaders = new TraktResponseHeaders();

            return ExceptionParameters.CreateAsync(requestMessage, responseMessage, traktHeaders, false);
        }
    }
}
