namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncWatchlistRemovePostTests
    {
        [Fact]
        public void TestTraktSyncWatchlistRemovePostValidate()
        {
            var syncWatchlistRemovePost = new TraktSyncWatchlistRemovePost();

            // movies = null, shows = null, seasons = null, episodes = null
            Action act = () => syncWatchlistRemovePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null
            syncWatchlistRemovePost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null
            syncWatchlistRemovePost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null
            syncWatchlistRemovePost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty
            syncWatchlistRemovePost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty
            syncWatchlistRemovePost.Movies.Add(new TraktSyncRemovePostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty
            syncWatchlistRemovePost.Movies.Clear();
            syncWatchlistRemovePost.Shows.Add(new TraktSyncRemovePostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty
            syncWatchlistRemovePost.Shows.Clear();
            syncWatchlistRemovePost.Seasons.Add(new TraktSyncRemovePostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item
            syncWatchlistRemovePost.Seasons.Clear();
            syncWatchlistRemovePost.Episodes.Add(new TraktSyncRemovePostEpisode());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncWatchlistRemovePostSerialization()
        {
            var post = new TraktSyncWatchlistRemovePost
            {
                Movies = [new TraktSyncRemovePostMovie { Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows =
                [
                    new TraktSyncRemovePostShow
                    {
                        Title = "Breaking Bad",
                        Year = 2008U,
                        IDs = new TraktShowIDs { Trakt = 1U },
                        Seasons = [new TraktSyncRemovePostShowSeason { Number = 1U, Episodes = [new TraktSyncRemovePostShowEpisode { Number = 1U }] }]
                    }
                ],
                Seasons = [new TraktSyncRemovePostSeason { Number = 1, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Episodes = [new TraktSyncRemovePostEpisode { IDs = new TraktEpisodeIDs { Trakt = 73640U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\syncremovepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncWatchlistRemovePostSerializationOmitsNullValues()
        {
            var post = new TraktSyncWatchlistRemovePost
            {
                Movies = [new TraktSyncRemovePostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\syncremovepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
