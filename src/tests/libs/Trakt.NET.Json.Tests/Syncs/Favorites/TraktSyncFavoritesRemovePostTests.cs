namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncFavoritesRemovePostTests
    {
        [Fact]
        public void TestTraktSyncFavoritesRemovePostValidate()
        {
            var syncFavoritesRemovePost = new TraktSyncFavoritesRemovePost();

            // movies = null, shows = null
            Action act = () => syncFavoritesRemovePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null
            syncFavoritesRemovePost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty
            syncFavoritesRemovePost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty
            syncFavoritesRemovePost.Movies.Add(new TraktSyncRemovePostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item
            syncFavoritesRemovePost.Movies.Clear();
            syncFavoritesRemovePost.Shows.Add(new TraktSyncRemovePostShow());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncFavoritesRemovePostSerialization()
        {
            var post = new TraktSyncFavoritesRemovePost
            {
                Movies = [new TraktSyncRemovePostMovie { Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows = [new TraktSyncRemovePostShow { Title = "Breaking Bad", Year = 2008U, IDs = new TraktShowIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Favorites\\syncfavoritesremovepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncFavoritesRemovePostSerializationOmitsNullValues()
        {
            var post = new TraktSyncFavoritesRemovePost
            {
                Movies = [new TraktSyncRemovePostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Favorites\\syncfavoritesremovepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
