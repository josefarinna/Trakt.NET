#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.PostRequests.Recommendations
{
    public sealed class UserRecommendationHidePersonPostRequestTests
    {
        private const string URIPath = "recommendations/people/123/hide";

        [Fact]
        public void TestUserRecommendationHidePersonPostRequestHasValidURIPath()
        {
            var request = new UserRecommendationHidePersonPostRequest { Id = "123" };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
            request.Content.ShouldBeNull();
        }

        [Fact]
        public void TestUserRecommendationHidePersonPostRequestHasValidOAuthRequirement()
        {
            var request = new UserRecommendationHidePersonPostRequest { Id = default! };
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestUserRecommendationHidePersonPostRequestIsPostRequest()
        {
            var request = new UserRecommendationHidePersonPostRequest { Id = default! };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestUserRecommendationHidePersonPostRequestHasCorrectRequestObjectType()
        {
            var request = new UserRecommendationHidePersonPostRequest { Id = default! };
            request.RequestObjectType.ShouldBe(TraktRequestObjectType.Person);
        }

        [Fact]
        public void TestUserRecommendationHidePersonPostRequestValidate()
        {
            var request = new UserRecommendationHidePersonPostRequest { Id = string.Empty };
            Action act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new UserRecommendationHidePersonPostRequest { Id = "  " };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new UserRecommendationHidePersonPostRequest { Id = "id with spaces" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }
    }
}

