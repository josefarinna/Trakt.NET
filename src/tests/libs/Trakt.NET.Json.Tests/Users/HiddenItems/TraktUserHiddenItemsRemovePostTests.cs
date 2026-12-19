namespace TraktNET.Json.Users
{
    public sealed class TraktUserHiddenItemsRemovePostTests
    {
        [Fact]
        public void TestTraktHiddenItemsRemovePostValidate()
        {
            var userHiddenItemsRemovePost = new TraktUserHiddenItemsRemovePost();

            // movies = null, shows = null, seasons = null, users = null
            Action act = () => userHiddenItemsRemovePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, users = null
            userHiddenItemsRemovePost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, users = null
            userHiddenItemsRemovePost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, users = null
            userHiddenItemsRemovePost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, users = empty
            userHiddenItemsRemovePost.Users = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, users = empty
            userHiddenItemsRemovePost.Movies.Add(new TraktUserHiddenItemsPostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, users = empty
            userHiddenItemsRemovePost.Movies.Clear();
            userHiddenItemsRemovePost.Shows.Add(new TraktUserHiddenItemsPostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, users = empty
            userHiddenItemsRemovePost.Shows.Clear();
            userHiddenItemsRemovePost.Seasons.Add(new TraktUserHiddenItemsPostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, users with at least one item
            userHiddenItemsRemovePost.Seasons.Clear();
            userHiddenItemsRemovePost.Users.Add(new TraktUser());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktUserHiddenItemsRemovePostSerialization()
        {
            var post = new TraktUserHiddenItemsRemovePost
            {
                Movies = [new TraktUserRemovePostMovie { Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows = [new TraktUserRemovePostShow { Title = "Breaking Bad", Year = 2008U, IDs = new TraktShowIDs { Trakt = 1U }, Seasons = [new TraktUserRemovePostShowSeason { Number = 1U }] }],
                Seasons = [new TraktUserRemovePostSeason { Number = 1, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Users = [new TraktUser { Username = "sean", IDs = new TraktUserIDs { Slug = "sean" } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\hiddenitemsremovepost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktUserHiddenItemsRemovePostSerializationOmitsNullValues()
        {
            var post = new TraktUserHiddenItemsRemovePost
            {
                Movies = [new TraktUserRemovePostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\hiddenitemsremovepost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
