using System.Net;

namespace TraktNET.PeopleModule
{
    public sealed class UnfollowPersonTests
    {
        private const uint PersonID = 1U;
        private const string PersonSlug = "danny-boyle";
        private static readonly TraktPersonIDs PersonIDs = new()
        {
            Trakt = PersonID,
            Slug = PersonSlug
        };
        private static readonly string UnfollowPersonUri = $"people/{PersonID}/follow";
        private static readonly string UnfollowPersonUriWithSlug = $"people/{PersonSlug}/follow";

        [Fact]
        public async Task TestUnfollowPersonWithID()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUri);
            ModuleTestUtility.AddMockExpectationResponse(client, UnfollowPersonUri, null, HttpStatusCode.NoContent);

            TraktResponse response = await client.People.UnfollowPersonAsync(PersonID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.Headers.ShouldNotBeNull();
            response.TraktHeaders.ShouldNotBeNull();
        }

        [Fact]
        public async Task TestUnfollowPersonWithSlug()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUriWithSlug, HttpStatusCode.NoContent);

            TraktResponse response = await client.People.UnfollowPersonAsync(PersonSlug, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestUnfollowPersonWithIDs()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUriWithSlug, HttpStatusCode.NoContent);

            TraktResponse response = await client.People.UnfollowPersonAsync(PersonIDs, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestUnfollowPersonWithPerson()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUriWithSlug, HttpStatusCode.NoContent);
            var person = new TraktPerson { IDs = PersonIDs };

            TraktResponse response = await client.People.UnfollowPersonAsync(person, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiPersonNotFoundException))]
        public async Task TestUnfollowPersonWithIDThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUri, statusCode);

            Func<Task<TraktResponse>> act = () => client.People.UnfollowPersonAsync(PersonID, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestUnfollowPersonWithIDsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnfollowPersonUriWithSlug, HttpStatusCode.NoContent);

            Func<Task<TraktResponse>> act = () => client.People.UnfollowPersonAsync(default(TraktPersonIDs)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.People.UnfollowPersonAsync(default(TraktPersonMinimal)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.People.UnfollowPersonAsync(new TraktPersonIDs(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.People.UnfollowPersonAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.People.UnfollowPersonAsync(string.Empty, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            act = () => client.People.UnfollowPersonAsync("  ", TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            act = () => client.People.UnfollowPersonAsync("person id", TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }
    }
}

