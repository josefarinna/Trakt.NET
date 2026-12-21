#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.Exceptions
{
    public class TraktApiAuthenticationDeviceExceptionTests
    {
        [Fact]
        public async Task TestTraktApiAuthenticationDeviceExceptionCreate()
        {
            ExceptionParameters parameters = await ExceptionsTestUtility.CreateMockExceptionParametersAsync(
                Constants.StatusCodes.NotFound, HttpMethod.Get);

            var exception = new TraktApiAuthenticationDeviceException("Not Found - invalid device code", parameters);

            exception.ShouldNotBeNull();
            exception.ShouldBeAssignableTo<TraktApiAuthenticationException>();
            exception.StatusCode.ShouldBe(Constants.StatusCodes.NotFound);
            exception.ReasonPhrase.ShouldBe(ExceptionsTestUtility.TestReasonPhrase);
            exception.HttpMethod.ShouldBe(HttpMethod.Get);
            exception.RequestUri.ShouldBe(new Uri(ExceptionsTestUtility.TestUri, UriKind.Relative));
            exception.ResponseContent.ShouldBe(ExceptionsTestUtility.TestResponseContent);
            exception.Headers.ShouldNotBeNull();
            exception.ContentHeaders.ShouldNotBeNull();
            exception.Message.ShouldBe("Trakt API request failed. Not Found - invalid device code");
        }
    }
}
