#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.GetRequests.People
{
    public sealed class PersonShowEpisodeCreditsGetRequestTests
    {
        private const string URIPath = "people/297737/shows/1388/episodes";

        [Theory]
        [InlineData(null, null, null, URIPath)]
        [InlineData(TraktExtendedInfo.None, null, null, URIPath)]
        [InlineData(TraktExtendedInfo.Full, null, null, $"{URIPath}?extended=full")]
        [InlineData(null, 2U, null, $"{URIPath}?page=2")]
        [InlineData(null, null, 20U, $"{URIPath}?limit=20")]
        [InlineData(TraktExtendedInfo.Full, 2U, 20U, $"{URIPath}?extended=full&page=2&limit=20")]
        public void TestPersonShowEpisodeCreditsGetRequestHasValidURIPath(TraktExtendedInfo? extendedInfo, uint? page, uint? limit, string expectedURIPath)
        {
            var request = new PersonShowEpisodeCreditsGetRequest
            {
                Id = "297737",
                ShowId = "1388",
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedURIPath, UriKind.Relative));
        }

        [Fact]
        public void TestPersonShowEpisodeCreditsGetRequestHasValidOAuthRequirement()
        {
            var request = new PersonShowEpisodeCreditsGetRequest { Id = default!, ShowId = default! };
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.NotRequired);
        }

        [Fact]
        public void TestPersonShowEpisodeCreditsGetRequestIsGetRequest()
        {
            var request = new PersonShowEpisodeCreditsGetRequest { Id = default!, ShowId = default! };
            request.Method.ShouldBe(HttpMethod.Get);
        }

        [Fact]
        public void TestPersonShowEpisodeCreditsGetRequestHasCorrectRequestObjectType()
        {
            var request = new PersonShowEpisodeCreditsGetRequest { Id = default!, ShowId = default! };
            request.RequestObjectType.ShouldBe(TraktRequestObjectType.Person);
        }

        [Fact]
        public void TestPersonShowEpisodeCreditsGetRequestValidate()
        {
            var request = new PersonShowEpisodeCreditsGetRequest { Id = string.Empty, ShowId = "1388" };
            Action act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonShowEpisodeCreditsGetRequest { Id = "  ", ShowId = "1388" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonShowEpisodeCreditsGetRequest { Id = "id with spaces", ShowId = "1388" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonShowEpisodeCreditsGetRequest { Id = "297737", ShowId = string.Empty };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonShowEpisodeCreditsGetRequest { Id = "297737", ShowId = "  " };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonShowEpisodeCreditsGetRequest { Id = "297737", ShowId = "show with spaces" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }
    }
}
