using System.Net;

namespace TraktNET.UsersModule
{
    public sealed class GetFollowedPeopleTests
    {
        private const string GetFollowedPeopleUri = "users/me/following/people";

        [Fact]
        public async Task TestGetFollowedPeople()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_people.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetFollowedPeopleUri, responseContent);

            TraktListResponse<TraktFollowedPerson> response = await client.Users.GetFollowedPeopleAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Headers.ShouldNotBeNull();
            response.TraktHeaders.ShouldNotBeNull();
            response.ContentHeaders.ShouldNotBeNull();
            response.Content.Count.ShouldBe(2);

            response.Content[0].FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-28T16:08:56.000Z"));
            response.Content[0].Person.ShouldNotBeNull();
            response.Content[0].Person!.Name.ShouldBe("Danny Boyle");

            response.Content[1].FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-27T10:30:00.000Z"));
            response.Content[1].Person.ShouldNotBeNull();
            response.Content[1].Person!.Name.ShouldBe("Bryan Cranston");
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestGetFollowedPeopleThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetFollowedPeopleUri, statusCode);

            Func<Task<TraktListResponse<TraktFollowedPerson>>> act = () => client.Users.GetFollowedPeopleAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}

