namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncRatingsPostTests
    {
        [Fact]
        public void TestTraktSyncRatingsPostValidate()
        {
            var syncRatingsPost = new TraktSyncRatingsPost();

            // movies = null, shows = null, seasons = null, episodes = null
            Action act = () => syncRatingsPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null
            syncRatingsPost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null
            syncRatingsPost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null
            syncRatingsPost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty
            syncRatingsPost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty
            syncRatingsPost.Movies.Add(new TraktSyncRatingsPostMovie());
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Movies[0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Movies[0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Movies[0].Rating = 1;
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty
            syncRatingsPost.Movies.Clear();
            syncRatingsPost.Shows.Add(new TraktSyncRatingsPostShow());
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Rating = 1;
            act.ShouldNotThrow();

            // shows with nested seasons
            syncRatingsPost.Shows[0].Rating = null;
            syncRatingsPost.Shows[0].Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons!.Add(new TraktSyncRatingsPostShowSeason());
            syncRatingsPost.Shows[0].Seasons![0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons![0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons![0].Rating = 1;
            act.ShouldNotThrow();

            // shows with nested seasons and episodes
            syncRatingsPost.Shows[0].Seasons![0].Rating = null;
            syncRatingsPost.Shows[0].Seasons![0].Episodes = [new TraktSyncRatingsPostShowEpisode()];
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons![0].Episodes![0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons![0].Episodes![0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Shows[0].Seasons![0].Episodes![0].Rating = 1;
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty
            syncRatingsPost.Shows.Clear();
            syncRatingsPost.Seasons.Add(new TraktSyncRatingsPostSeason());
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Seasons[0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Seasons[0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Seasons[0].Rating = 1;
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item
            syncRatingsPost.Seasons.Clear();
            syncRatingsPost.Episodes.Add(new TraktSyncRatingsPostEpisode());
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Episodes[0].Rating = 0;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Episodes[0].Rating = 11;
            act.ShouldThrow<TraktPostValidationException>();

            syncRatingsPost.Episodes[0].Rating = 1;
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncRatingsPostSerialization()
        {
            var post = new TraktSyncRatingsPost
            {
                Movies = [new TraktSyncRatingsPostMovie { Rating = 8, RatedAt = new DateTime(2014, 9, 1, 9, 10, 11, DateTimeKind.Utc), Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows =
                [
                    new TraktSyncRatingsPostShow
                    {
                        Rating = 9,
                        Title = "Breaking Bad",
                        Year = 2008U,
                        IDs = new TraktShowIDs { Trakt = 1U },
                        Seasons =
                        [
                            new TraktSyncRatingsPostShowSeason
                            {
                                Number = 1U,
                                Rating = 7,
                                Episodes = [new TraktSyncRatingsPostShowEpisode { Number = 1U, Rating = 10 }]
                            }
                        ]
                    }
                ],
                Seasons = [new TraktSyncRatingsPostSeason { Rating = 6, Number = 1, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Episodes = [new TraktSyncRatingsPostEpisode { Rating = 5, IDs = new TraktEpisodeIDs { Trakt = 73640U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Ratings\\syncratingspost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncRatingsPostSerializationOmitsNullValues()
        {
            var post = new TraktSyncRatingsPost
            {
                Movies = [new TraktSyncRatingsPostMovie { Rating = 8, IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Ratings\\syncratingspost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
