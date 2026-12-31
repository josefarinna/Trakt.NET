#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.DeleteRequests.Recommendations
{
    public sealed class UserRecommendationUnhidePersonDeleteRequestTests
    {
        private const string URIPath = "recommendations/people/123/hide";

        [Fact]
        public void TestUserRecommendationUnhidePersonDeleteRequestHasValidURIPath()
        {
            var request = new UserRecommendationUnhidePersonDeleteRequest { Id = "123" };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
            request.Content.ShouldBeNull();
        }

        [Fact]
        public void TestUserRecommendationUnhidePersonDeleteRequestHasValidOAuthRequirement()
        {
            var request = new UserRecommendationUnhidePersonDeleteRequest { Id = default! };
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestUserRecommendationUnhidePersonDeleteRequestIsDeleteRequest()
        {
            var request = new UserRecommendationUnhidePersonDeleteRequest { Id = default! };
            request.Method.ShouldBe(HttpMethod.Delete);
        }

        [Fact]
        public void TestUserRecommendationUnhidePersonDeleteRequestHasCorrectRequestObjectType()
        {
            var request = new UserRecommendationUnhidePersonDeleteRequest { Id = default! };
            request.RequestObjectType.ShouldBe(TraktRequestObjectType.Person);
        }

        [Fact]
        public void TestUserRecommendationUnhidePersonDeleteRequestValidate()
        {
            var request = new UserRecommendationUnhidePersonDeleteRequest { Id = string.Empty };
            Action act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new UserRecommendationUnhidePersonDeleteRequest { Id = "  " };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new UserRecommendationUnhidePersonDeleteRequest { Id = "id with spaces" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }
    }
}

