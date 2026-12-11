using System.Net;

namespace TraktNET.PeopleModule
{
    public sealed class GetPersonShowEpisodeCreditsTests
    {
        private const uint PersonID = 297737U;
        private const string PersonSlug = "bryan-cranston";
        private const uint ShowID = 1388U;
        private const string ShowSlug = "breaking-bad";
        private const string BaseUri = "people/297737/shows/1388/episodes";

        [Theory]
        [InlineData(null, null, null, BaseUri)]
        [InlineData(TraktExtendedInfo.Full, null, null, $"{BaseUri}?extended=full")]
        [InlineData(null, 2U, null, $"{BaseUri}?page=2")]
        [InlineData(null, null, 20U, $"{BaseUri}?limit=20")]
        [InlineData(TraktExtendedInfo.Full, 2U, 20U, $"{BaseUri}?extended=full&page=2&limit=20")]
        public async Task TestGetPersonShowEpisodeCreditsWithID(TraktExtendedInfo? extendedInfo, uint? page, uint? limit, string expectedUri)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People\\personshowepisodecredits.json");

            TraktClient client = ModuleTestUtility.GetClient(expectedUri, responseContent, page ?? 1U, 3U, limit ?? 10U, 25U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> response = await client.People.GetPersonShowEpisodeCreditsAsync(
                PersonID, ShowID, extendedInfo, page, limit, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Count.ShouldBe(2);
            response.Page.ShouldBe(page ?? 1U);
            response.Limit.ShouldBe(limit ?? 10U);
            response.PageCount.ShouldBe(3U);
            response.ItemCount.ShouldBe(25U);

            TraktPersonShowEpisodeCredit[] items = [.. response.Content];
            items[0].Characters.ShouldNotBeNull();
            items[0].Characters!.ShouldBe(["Walter White"]);
            items[0].Jobs.ShouldNotBeNull();
            items[0].Jobs!["directing"].ShouldBe(["Director"]);
            items[0].Jobs!["production"].ShouldBe(["Producer"]);
            items[0].Episode.ShouldNotBeNull();
            items[0].Episode!.Season.ShouldBe(2U);
            items[0].Episode!.Number.ShouldBe(1U);
            items[0].Episode!.Title.ShouldBe("Seven Thirty-Seven");

            items[1].Characters.ShouldNotBeNull();
            items[1].Characters!.ShouldBeEmpty();
            items[1].Jobs.ShouldNotBeNull();
            items[1].Jobs!["directing"].ShouldBe(["Director"]);
            items[1].Episode.ShouldNotBeNull();
            items[1].Episode!.Season.ShouldBe(5U);
            items[1].Episode!.Number.ShouldBe(9U);
            items[1].Episode!.Title.ShouldBe("Blood Money");
        }

        [Fact]
        public async Task TestGetPersonShowEpisodeCreditsWithSlug()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People\\personshowepisodecredits.json");

            TraktClient client = ModuleTestUtility.GetClient($"people/{PersonSlug}/shows/{ShowSlug}/episodes", responseContent, 1U, 1U, 10U, 2U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> response = await client.People.GetPersonShowEpisodeCreditsAsync(
                PersonSlug, ShowSlug, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetPersonShowEpisodeCreditsWithIDs()
        {
            var personIDs = new TraktPersonIDs { Trakt = PersonID, Slug = PersonSlug };
            var showIDs = new TraktShowIDs { Trakt = ShowID, Slug = ShowSlug };

            string responseContent = await TestUtility.GetJsonFileContentAsync("People\\personshowepisodecredits.json");

            TraktClient client = ModuleTestUtility.GetClient($"people/{PersonSlug}/shows/{ShowSlug}/episodes", responseContent, 1U, 1U, 10U, 2U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> response = await client.People.GetPersonShowEpisodeCreditsAsync(
                personIDs, showIDs, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetPersonShowEpisodeCreditsWithPersonAndShow()
        {
            var person = new TraktPerson { IDs = new TraktPersonIDs { Trakt = PersonID, Slug = PersonSlug } };
            var show = new TraktShow { IDs = new TraktShowIDs { Trakt = ShowID, Slug = ShowSlug } };

            string responseContent = await TestUtility.GetJsonFileContentAsync("People\\personshowepisodecredits.json");

            TraktClient client = ModuleTestUtility.GetClient($"people/{PersonSlug}/shows/{ShowSlug}/episodes", responseContent, 1U, 1U, 10U, 2U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> response = await client.People.GetPersonShowEpisodeCreditsAsync(
                person, show, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Content.Count.ShouldBe(2);
        }

        [Fact]
        public async Task TestGetPersonShowEpisodeCreditsWithIDPagingPreviousAndNext()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("People\\personshowepisodecredits.json");

            TraktClient client = ModuleTestUtility.GetClient($"{BaseUri}?page=2&limit=10", responseContent, 2U, 3U, 10U, 25U);

            TraktPagedResponse<TraktPersonShowEpisodeCredit> page2 = await client.People.GetPersonShowEpisodeCreditsAsync(
                PersonID, ShowID, page: 2U, limit: 10U, cancellationToken: TestContext.Current.CancellationToken);

            page2.HasPreviousPage.ShouldBeTrue();
            page2.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetClient(client, $"{BaseUri}?page=1&limit=10", responseContent, 1U, 3U, 10U, 25U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> page1 = await page2.GetPreviousPageAsync(TestContext.Current.CancellationToken);
            page1.Page.ShouldBe(1U);
            page1.HasPreviousPage.ShouldBeFalse();
            page1.HasNextPage.ShouldBeTrue();

            ModuleTestUtility.SetClient(client, $"{BaseUri}?page=3&limit=10", responseContent, 3U, 3U, 10U, 25U);
            TraktPagedResponse<TraktPersonShowEpisodeCredit> page3 = await page2.GetNextPageAsync(TestContext.Current.CancellationToken);
            page3.Page.ShouldBe(3U);
            page3.HasPreviousPage.ShouldBeTrue();
            page3.HasNextPage.ShouldBeFalse();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiPersonNotFoundException))]
        public async Task TestGetPersonShowEpisodeCreditsWithIDThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetClient(BaseUri, statusCode);

            Func<Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>>> act = ()
                => client.People.GetPersonShowEpisodeCreditsAsync(PersonID, ShowID, cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestGetPersonShowEpisodeCreditsWithIDsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetClient(BaseUri, "[]");

            await Should.ThrowAsync<ArgumentException>(() => client.People.GetPersonShowEpisodeCreditsAsync(0U, ShowID, cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentException>(() => client.People.GetPersonShowEpisodeCreditsAsync(PersonID, 0U, cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentNullException>(() => client.People.GetPersonShowEpisodeCreditsAsync((TraktPersonIDs)null!, new TraktShowIDs { Trakt = ShowID }, cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentNullException>(() => client.People.GetPersonShowEpisodeCreditsAsync(new TraktPersonIDs { Trakt = PersonID }, (TraktShowIDs)null!, cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentException>(() => client.People.GetPersonShowEpisodeCreditsAsync(new TraktPersonIDs(), new TraktShowIDs { Trakt = ShowID }, cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentException>(() => client.People.GetPersonShowEpisodeCreditsAsync(new TraktPersonIDs { Trakt = PersonID }, new TraktShowIDs(), cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentNullException>(() => client.People.GetPersonShowEpisodeCreditsAsync((TraktPerson)null!, new TraktShow(), cancellationToken: TestContext.Current.CancellationToken));
            await Should.ThrowAsync<ArgumentNullException>(() => client.People.GetPersonShowEpisodeCreditsAsync(new TraktPerson(), (TraktShow)null!, cancellationToken: TestContext.Current.CancellationToken));
        }
    }
}
