using System.Net;

namespace TraktNET.SyncModule
{
    public sealed class AddWatchlistItemsTests
    {
        private const string AddWatchlistItemsUri = "sync/watchlist";

        [Fact]
        public async Task TestAddWatchlistItems()
        {
            var content = new TraktSyncWatchlistPost
            {
                Movies = [new TraktSyncWatchlistPostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Syncs\\Watchlist\\syncwatchlistpostresponse.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(AddWatchlistItemsUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddWatchlistItemsUri, """{"movies":[{"ids":{"trakt":1}}]}""", responseContent);

            TraktResponse<TraktSyncWatchlistPostResponse> response = await client.Sync.AddWatchlistItemsAsync(content, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktSyncWatchlistPostResponse responseValue = response.Content;

            responseValue.Added.ShouldNotBeNull();
            responseValue.Added.Movies.ShouldBe(1U);
            responseValue.Added.Episodes.ShouldBe(2U);
            responseValue.Added.Shows.ShouldBe(1U);
            responseValue.Added.Seasons.ShouldBe(1U);

            responseValue.Existing.ShouldNotBeNull();
            responseValue.Existing.Movies.ShouldBe(0U);
            responseValue.Existing.Episodes.ShouldBe(0U);
            responseValue.Existing.Shows.ShouldBe(1U);
            responseValue.Existing.Seasons.ShouldBe(0U);

            responseValue.NotFound.ShouldNotBeNull();
            responseValue.NotFound.Movies.ShouldNotBeNull();
            responseValue.NotFound.Movies.Count.ShouldBe(1);

            TraktPostResponseNotFoundMovie[] movies = [.. responseValue.NotFound.Movies];

            movies[0].IDs.ShouldNotBeNull();
            movies[0].IDs!.Trakt.ShouldBeNull();
            movies[0].IDs!.Slug.ShouldBeNullOrEmpty();
            movies[0].IDs!.IMDB.ShouldBe("tt0000111");
            movies[0].IDs!.TMDB.ShouldBeNull();

            responseValue.NotFound.Shows.ShouldNotBeNull();
            responseValue.NotFound.Shows.Count.ShouldBe(0);
            responseValue.NotFound.Seasons.ShouldNotBeNull();
            responseValue.NotFound.Seasons.Count.ShouldBe(0);
            responseValue.NotFound.Episodes.ShouldNotBeNull();
            responseValue.NotFound.Episodes.Count.ShouldBe(0);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestAddWatchlistItemsThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddWatchlistItemsUri, statusCode);

            var content = new TraktSyncWatchlistPost
            {
                Movies = [new TraktSyncWatchlistPostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            Func<Task<TraktResponse<TraktSyncWatchlistPostResponse>>> act = () => client.Sync.AddWatchlistItemsAsync(content, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestAddWatchlistItemsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddWatchlistItemsUri, HttpStatusCode.OK);

            Func<Task<TraktResponse<TraktSyncWatchlistPostResponse>>> act = () => client.Sync.AddWatchlistItemsAsync(default!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            var content = new TraktSyncWatchlistPost();
            act = () => client.Sync.AddWatchlistItemsAsync(content, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktPostValidationException>();

            content.Movies = [];
            act = () => client.Sync.AddWatchlistItemsAsync(content, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktPostValidationException>();

        }
    }
}
