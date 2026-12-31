#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.GetRequests.Users
{
    public sealed class UserFollowedPeopleTitlesGetRequestTests
    {
        private const string URIPath = "users/me/following/people/titles";

        [Theory]
        [InlineData(null, null, URIPath)]
        [InlineData(2U, null, $"{URIPath}?page=2")]
        [InlineData(null, 20U, $"{URIPath}?limit=20")]
        [InlineData(2U, 20U, $"{URIPath}?page=2&limit=20")]
        public void TestUserFollowedPeopleTitlesGetRequestHasValidURIPath(uint? page, uint? limit, string expectedUri)
        {
            var request = new UserFollowedPeopleTitlesGetRequest
            {
                Page = page,
                Limit = limit
            };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(expectedUri, UriKind.Relative));
        }

        [Fact]
        public void TestUserFollowedPeopleTitlesGetRequestHasValidOAuthRequirement()
        {
            var request = new UserFollowedPeopleTitlesGetRequest();
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestUserFollowedPeopleTitlesGetRequestIsGetRequest()
        {
            var request = new UserFollowedPeopleTitlesGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}

