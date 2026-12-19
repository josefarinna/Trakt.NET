namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncHistoryPostTests
    {
        private static readonly DateTime WatchedAt = new(2014, 9, 1, 9, 10, 11, DateTimeKind.Utc);

        [Fact]
        public void TestTraktSyncHistoryPostValidate()
        {
            var syncHistoryPost = new TraktSyncHistoryPost();

            // movies = null, shows = null, seasons = null, episodes = null
            Action act = () => syncHistoryPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null
            syncHistoryPost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null
            syncHistoryPost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null
            syncHistoryPost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty
            syncHistoryPost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty
            syncHistoryPost.Movies.Add(new TraktSyncHistoryPostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty
            syncHistoryPost.Movies.Clear();
            syncHistoryPost.Shows.Add(new TraktSyncHistoryPostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty
            syncHistoryPost.Shows.Clear();
            syncHistoryPost.Seasons.Add(new TraktSyncHistoryPostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item
            syncHistoryPost.Seasons.Clear();
            syncHistoryPost.Episodes.Add(new TraktSyncHistoryPostEpisode());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncHistoryPostSerialization()
        {
            var post = new TraktSyncHistoryPost
            {
                Movies = [new TraktSyncHistoryPostMovie { WatchedAt = WatchedAt, Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows =
                [
                    new TraktSyncHistoryPostShow
                    {
                        WatchedAt = TraktWatchedAt.Released,
                        Title = "Breaking Bad",
                        Year = 2008U,
                        IDs = new TraktShowIDs { Trakt = 1U },
                        Seasons =
                        [
                            new TraktSyncHistoryPostShowSeason
                            {
                                Number = 1U,
                                WatchedAt = TraktWatchedAt.Unknown,
                                Episodes = [new TraktSyncHistoryPostShowEpisode { Number = 1U, WatchedAt = TraktWatchedAt.Now }]
                            }
                        ]
                    }
                ],
                Seasons = [new TraktSyncHistoryPostSeason { WatchedAt = WatchedAt, Number = 1, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Episodes = [new TraktSyncHistoryPostEpisode { WatchedAt = WatchedAt, IDs = new TraktEpisodeIDs { Trakt = 73640U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\History\\synchistorypost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncHistoryPostSerializationOmitsNullValues()
        {
            var post = new TraktSyncHistoryPost
            {
                Movies = [new TraktSyncHistoryPostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\History\\synchistorypost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
