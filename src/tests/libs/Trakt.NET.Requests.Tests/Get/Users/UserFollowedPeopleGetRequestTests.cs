#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.GetRequests.Users
{
    public sealed class UserFollowedPeopleGetRequestTests
    {
        private const string URIPath = "users/me/following/people";

        [Fact]
        public void TestUserFollowedPeopleGetRequestHasValidURIPath()
        {
            var request = new UserFollowedPeopleGetRequest();

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
        }

        [Fact]
        public void TestUserFollowedPeopleGetRequestHasValidOAuthRequirement()
        {
            var request = new UserFollowedPeopleGetRequest();
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestUserFollowedPeopleGetRequestIsGetRequest()
        {
            var request = new UserFollowedPeopleGetRequest();
            request.Method.ShouldBe(HttpMethod.Get);
        }
    }
}

