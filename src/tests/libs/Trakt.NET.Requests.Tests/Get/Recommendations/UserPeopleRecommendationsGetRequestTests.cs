#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.GetRequests.Recommendations
{
    public sealed class UserPeopleRecommendationsGetRequestTests
    {
        private const string URIPath = "recommendations/people";

        [Fact]
        public void TestUserPeopleRecommendationsGetRequestHasValidURIPath()
        {
            var request = new UserPeopleRecommendationsGetRequest();

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestUserPeopleRecommendationsGetRequestHasValidOAuthRequirement()
        {
            var request = new UserPeopleRecommendationsGetRequest();
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestUserPeopleRecommendationsGetRequestIsGetRequest()
        {
            var request = new UserPeopleRecommendationsGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}

