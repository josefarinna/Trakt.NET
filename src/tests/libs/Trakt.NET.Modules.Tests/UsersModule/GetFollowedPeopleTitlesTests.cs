using System.Net;

namespace TraktNET.UsersModule
{
    public sealed class GetFollowedPeopleTitlesTests
    {
        private const string GetFollowedPeopleTitlesUri = "users/me/following/people/titles";
        private const uint Page = 2U;
        private const uint Limit = 4U;
        private const uint TitlesCount = 2U;

        [Theory]
        [InlineData(null, null, GetFollowedPeopleTitlesUri)]
        [InlineData(Page, null, $"{GetFollowedPeopleTitlesUri}?page=2")]
        [InlineData(null, Limit, $"{GetFollowedPeopleTitlesUri}?limit=4")]
        [InlineData(Page, Limit, $"{GetFollowedPeopleTitlesUri}?page=2&limit=4")]
        public async Task TestGetFollowedPeopleTitles(uint? page, uint? limit, string requestUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_people_titles.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(requestUri, responseContent, page, 1, limit, TitlesCount);

            TraktPagedResponse<TraktFollowedPersonTitle> response = await client.Users.GetFollowedPeopleTitlesAsync(page, limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Count.ShouldBe((int)TitlesCount);
            response.ItemCount.ShouldBe(TitlesCount);
            response.Limit.ShouldBe(limit ?? 10U);
            response.Page.ShouldBe(page ?? 1U);
            response.PageCount.ShouldBe(1U);

            response.Content[0].Type.ShouldBe(TraktPersonTitleType.Movie);
            response.Content[0].Movie.ShouldNotBeNull();
            response.Content[0].Movie!.Title.ShouldBe("Antarctica");
            response.Content[0].People.ShouldNotBeNull();
            response.Content[0].People![0].Roles.ShouldBe([TraktFollowedPersonRole.Directing, TraktFollowedPersonRole.Writing]);

            response.Content[1].Type.ShouldBe(TraktPersonTitleType.Show);
            response.Content[1].Show.ShouldNotBeNull();
            response.Content[1].Show!.Title.ShouldBe("Upcoming Drama");
        }

        [Fact]
        public async Task TestGetFollowedPeopleTitlesPagingGetPreviousPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_people_titles.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient($"{GetFollowedPeopleTitlesUri}?page=2&limit={Limit}",
                responseContent, 2, 2, Limit, TitlesCount);

            TraktPagedResponse<TraktFollowedPersonTitle> response = await client.Users.GetFollowedPeopleTitlesAsync(2, Limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Page.ShouldBe(2U);
            response.PageCount.ShouldBe(2U);
            response.HasPreviousPage.ShouldBeTrue();
            response.HasNextPage.ShouldBeFalse();

            ModuleTestUtility.SetClient(client, $"{GetFollowedPeopleTitlesUri}?page=1&limit={Limit}",
                responseContent, 1, 2, Limit, TitlesCount);

            response = await response.GetPreviousPageAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Page.ShouldBe(1U);
            response.PageCount.ShouldBe(2U);
            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeTrue();
        }

        [Fact]
        public async Task TestGetFollowedPeopleTitlesPagingGetNextPage()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People/followed_people_titles.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient($"{GetFollowedPeopleTitlesUri}?page=1&limit={Limit}",
                responseContent, 1, 2, Limit, TitlesCount);

            TraktPagedResponse<TraktFollowedPersonTitle> response = await client.Users.GetFollowedPeopleTitlesAsync(1, Limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Page.ShouldBe(1U);
            response.PageCount.ShouldBe(2U);
            response.HasPreviousPage.ShouldBeFalse();
            response.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetClient(client, $"{GetFollowedPeopleTitlesUri}?page=2&limit={Limit}",
                responseContent, 2, 2, Limit, TitlesCount);

            response = await response.GetNextPageAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Page.ShouldBe(2U);
            response.PageCount.ShouldBe(2U);
            response.HasPreviousPage.ShouldBeTrue();
            response.HasNextPage.ShouldBeFalse();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestGetFollowedPeopleTitlesThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetFollowedPeopleTitlesUri, statusCode);

            Func<Task<TraktPagedResponse<TraktFollowedPersonTitle>>> act = () => client.Users.GetFollowedPeopleTitlesAsync(cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}

