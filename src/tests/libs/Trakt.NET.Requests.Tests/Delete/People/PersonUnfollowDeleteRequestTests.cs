#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.DeleteRequests.People
{
    public sealed class PersonUnfollowDeleteRequestTests
    {
        private const string PersonID = "danny-boyle";
        private const string URIPath = "people/danny-boyle/follow";

        [Fact]
        public void TestPersonUnfollowDeleteRequestHasValidURIPath()
        {
            var request = new PersonUnfollowDeleteRequest { Id = PersonID };

            request.BuildUri();
            request.RequestUri.ShouldBe(new Uri(URIPath, UriKind.Relative));
            request.Content.ShouldBeNull();
        }

        [Fact]
        public void TestPersonUnfollowDeleteRequestHasValidOAuthRequirement()
        {
            var request = new PersonUnfollowDeleteRequest { Id = PersonID };
            request.OAuthRequirement.ShouldBe(TraktOAuthRequirement.Required);
        }

        [Fact]
        public void TestPersonUnfollowDeleteRequestIsDeleteRequest()
        {
            var request = new PersonUnfollowDeleteRequest { Id = PersonID };
            request.Method.ShouldBe(HttpMethod.Delete);
        }

        [Fact]
        public void TestPersonUnfollowDeleteRequestHasCorrectRequestObjectType()
        {
            var request = new PersonUnfollowDeleteRequest { Id = PersonID };
            request.RequestObjectType.ShouldBe(TraktRequestObjectType.Person);
        }

        [Fact]
        public void TestPersonUnfollowDeleteRequestValidate()
        {
            var request = new PersonUnfollowDeleteRequest { Id = string.Empty };
            Action act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonUnfollowDeleteRequest { Id = "  " };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();

            request = new PersonUnfollowDeleteRequest { Id = "id with spaces" };
            act = () => request.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }
    }
}

