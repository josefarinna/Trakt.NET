using System.Net;

namespace TraktNET.PeopleModule
{
    public sealed class FollowPersonTests
    {
        private const uint PersonID = 1U;
        private const string PersonSlug = "danny-boyle";
        private static readonly TraktPersonIDs PersonIDs = new()
        {
            Trakt = PersonID,
            Slug = PersonSlug
        };
        private static readonly string FollowPersonUri = $"people/{PersonID}/follow";
        private static readonly string FollowPersonUriWithSlug = $"people/{PersonSlug}/follow";

        [Fact]
        public async Task TestFollowPersonWithID()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_person.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUri);
            ModuleTestUtility.AddMockExpectationResponse(client, FollowPersonUri, null, responseContent);

            TraktResponse<TraktFollowedPerson> response = await client.People.FollowPersonAsync(PersonID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Headers.ShouldNotBeNull();
            response.TraktHeaders.ShouldNotBeNull();
            response.ContentHeaders.ShouldNotBeNull();

            response.Content.FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-28T16:08:56.000Z"));
            response.Content.Person.ShouldNotBeNull();
            response.Content.Person.Name.ShouldBe("Danny Boyle");
            response.Content.Person.IDs.ShouldNotBeNull();
            response.Content.Person.IDs.Trakt.ShouldBe(1U);
            response.Content.Person.IDs.Slug.ShouldBe("danny-boyle");
        }

        [Fact]
        public async Task TestFollowPersonWithSlug()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_person.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUriWithSlug, responseContent);

            TraktResponse<TraktFollowedPerson> response = await client.People.FollowPersonAsync(PersonSlug, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Person.ShouldNotBeNull();
            response.Content.Person.Name.ShouldBe("Danny Boyle");
        }

        [Fact]
        public async Task TestFollowPersonWithIDs()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_person.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUriWithSlug, responseContent);

            TraktResponse<TraktFollowedPerson> response = await client.People.FollowPersonAsync(PersonIDs, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
        }

        [Fact]
        public async Task TestFollowPersonWithPerson()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_person.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUriWithSlug, responseContent);
            var person = new TraktPerson { IDs = PersonIDs };

            TraktResponse<TraktFollowedPerson> response = await client.People.FollowPersonAsync(person, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiPersonNotFoundException))]
        [InlineData(HttpStatusCode.Conflict, typeof(TraktApiConflictException))]
        [InlineData((HttpStatusCode)420, typeof(TraktApiAccountLimitException))]
        public async Task TestFollowPersonWithIDThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUri, statusCode);

            Func<Task<TraktResponse<TraktFollowedPerson>>> act = () => client.People.FollowPersonAsync(PersonID, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestFollowPersonWithIDsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(FollowPersonUriWithSlug, HttpStatusCode.Created);

            Func<Task<TraktResponse<TraktFollowedPerson>>> act = () => client.People.FollowPersonAsync(default(TraktPersonIDs)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.People.FollowPersonAsync(default(TraktPersonMinimal)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.People.FollowPersonAsync(new TraktPersonIDs(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.People.FollowPersonAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.People.FollowPersonAsync(string.Empty, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            act = () => client.People.FollowPersonAsync("  ", TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            act = () => client.People.FollowPersonAsync("person id", TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }
    }
}

