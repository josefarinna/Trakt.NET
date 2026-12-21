using System.Net;

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.Exceptions
{
    public class TraktApiExceptionTests
    {
        [Fact]
        public async Task TestTraktApiExceptionCreate()
        {
#if TRAKT_NET_4XX_FRAMEWORK_TARGET
            var httpStatusCode = (HttpStatusCode)451;
#else
            HttpStatusCode httpStatusCode = HttpStatusCode.UnavailableForLegalReasons;
#endif

            // Test with a random unused status code
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                httpStatusCode, HttpMethod.Get);

            var exception = TraktApiException.Create(parameters);

            exception.ShouldNotBeNull();
            exception.StatusCode.ShouldBe(httpStatusCode);
            exception.ReasonPhrase.ShouldBe(ExceptionsTestUtility.TestReasonPhrase);
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Trakt API request failed. Response status code does not indicate success: 451");
        }

        [Fact]
        public async Task TestTraktApiExceptionCreateWithoutContent()
        {
            var requestMessage = new MockRequest(HttpMethod.Get, new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative), string.Empty, 0, 0);

            // The content is null on .NET Framework and an empty content on .NET.
            var responseMessage = new HttpResponseMessage(HttpStatusCode.InternalServerError);

            ExceptionParameters parameters = await ExceptionParameters.CreateAsync(requestMessage, responseMessage, new TraktResponseHeaders(), false,
                                                                                   TestContext.Current.CancellationToken);

            var exception = TraktApiException.Create(parameters);

            // The response message is disposed after the exception is created, as the request handler does.
            responseMessage.Dispose();

            exception.ResponseContent.ShouldBeEmpty();
            exception.ReasonPhrase.ShouldBe("Internal Server Error");
            exception.ContentHeaders.ShouldNotBeNull();
            exception.ContentHeaders.ContentLength.ShouldBe(0);
            exception.ContentHeaders.ContentType.ShouldBeNull();
        }
    }
}
