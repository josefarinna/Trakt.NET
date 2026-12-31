#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.PostRequests.People
{
    public sealed class PersonFollowPostRequestTests
    {
        private const string PersonID = "danny-boyle";
        private const string URIPath = "people/danny-boyle/follow";

        [Fact]
        public void TestPersonFollowPostRequestHasValidURIPath()
        {
            var request = new PersonFollowPostRequest { Id = PersonID };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
            request.Content.ShouldBeNull();
        }

        [Fact]
        public void TestPersonFollowPostRequestHasValidOAuthRequirement()
        {
            var request = new PersonFollowPostRequest { Id = PersonID };
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestPersonFollowPostRequestIsPostRequest()
        {
            var request = new PersonFollowPostRequest { Id = PersonID };
            request.Method.ShouldBe(HttpMethod.Post);
        }

        [Fact]
        public void TestPersonFollowPostRequestHasCorrectRequestObjectType()
        {
            var request = new PersonFollowPostRequest { Id = PersonID };
            request.RequestObjectType.ShouldBe(TraktRequestObjectType.Person);
        }

        [Fact]
        public void TestPersonFollowPostRequestValidate()
        {
            var request = new PersonFollowPostRequest { Id = string.Empty };
            Action act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonFollowPostRequest { Id = "  " };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonFollowPostRequest { Id = "id with spaces" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }
    }
}

