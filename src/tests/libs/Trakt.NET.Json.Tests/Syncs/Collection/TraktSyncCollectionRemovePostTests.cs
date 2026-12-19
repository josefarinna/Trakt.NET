namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncCollectionRemovePostTests
    {
        [Fact]
        public void TestTraktSyncCollectionRemovePostValidate()
        {
            var syncCollectionRemovePost = new TraktSyncCollectionRemovePost();

            // movies = null, shows = null, seasons = null, episodes = null
            Action act = () => syncCollectionRemovePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null
            syncCollectionRemovePost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null
            syncCollectionRemovePost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null
            syncCollectionRemovePost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty
            syncCollectionRemovePost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty
            syncCollectionRemovePost.Movies.Add(new TraktSyncRemovePostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty
            syncCollectionRemovePost.Movies.Clear();
            syncCollectionRemovePost.Shows.Add(new TraktSyncRemovePostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty
            syncCollectionRemovePost.Shows.Clear();
            syncCollectionRemovePost.Seasons.Add(new TraktSyncRemovePostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item
            syncCollectionRemovePost.Seasons.Clear();
            syncCollectionRemovePost.Episodes.Add(new TraktSyncRemovePostEpisode());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncCollectionRemovePostSerialization()
        {
            var post = new TraktSyncCollectionRemovePost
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
        public async Task TestTraktSyncCollectionRemovePostSerializationOmitsNullValues()
        {
            var post = new TraktSyncCollectionRemovePost
            {
                Movies = [new TraktSyncRemovePostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\syncremovepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
