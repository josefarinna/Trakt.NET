namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncHistoryRemovePostTests
    {
        [Fact]
        public void TestTraktSyncHistoryRemovePostValidate()
        {
            var syncHistoryRemovePost = new TraktSyncHistoryRemovePost();

            // movies = null, shows = null, seasons = null, episodes = null, history ids = null
            Action act = () => syncHistoryRemovePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null, history ids = null
            syncHistoryRemovePost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null, history ids = null
            syncHistoryRemovePost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null, history ids = null
            syncHistoryRemovePost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty, history ids = null
            syncHistoryRemovePost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty, history ids = empty
            syncHistoryRemovePost.HistoryIDs = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty, history ids = empty
            syncHistoryRemovePost.Movies.Add(new TraktSyncRemovePostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty, history ids = empty
            syncHistoryRemovePost.Movies.Clear();
            syncHistoryRemovePost.Shows.Add(new TraktSyncRemovePostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty, history ids = empty
            syncHistoryRemovePost.Shows.Clear();
            syncHistoryRemovePost.Seasons.Add(new TraktSyncRemovePostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item, history ids = empty
            syncHistoryRemovePost.Seasons.Clear();
            syncHistoryRemovePost.Episodes.Add(new TraktSyncRemovePostEpisode());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes = empty, history ids with at least one item
            syncHistoryRemovePost.Episodes.Clear();
            syncHistoryRemovePost.HistoryIDs.Add(10);
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncHistoryRemovePostSerialization()
        {
            var post = new TraktSyncHistoryRemovePost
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
                Episodes = [new TraktSyncRemovePostEpisode { IDs = new TraktEpisodeIDs { Trakt = 73640U } }],
                HistoryIDs = [1UL, 13UL]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\History\\synchistoryremovepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncHistoryRemovePostSerializationOmitsNullValues()
        {
            var post = new TraktSyncHistoryRemovePost
            {
                HistoryIDs = [1UL, 13UL]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\History\\synchistoryremovepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
