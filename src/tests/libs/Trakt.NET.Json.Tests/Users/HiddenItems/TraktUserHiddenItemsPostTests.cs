namespace TraktNET.Json.Users
{
    public sealed class TraktUserHiddenItemsPostTests
    {
        private static readonly DateTime HiddenAt = new(2014, 9, 1, 9, 10, 11, DateTimeKind.Utc);

        [Fact]
        public void TestTraktHiddenItemsPostValidate()
        {
            var userHiddenItemsPost = new TraktUserHiddenItemsPost();

            // movies = null, shows = null, seasons = null, users = null
            Action act = () => userHiddenItemsPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, users = null
            userHiddenItemsPost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, users = null
            userHiddenItemsPost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, users = null
            userHiddenItemsPost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, users = empty
            userHiddenItemsPost.Users = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, users = empty
            userHiddenItemsPost.Movies.Add(new TraktUserHiddenItemsPostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, users = empty
            userHiddenItemsPost.Movies.Clear();
            userHiddenItemsPost.Shows.Add(new TraktUserHiddenItemsPostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, users = empty
            userHiddenItemsPost.Shows.Clear();
            userHiddenItemsPost.Seasons.Add(new TraktUserHiddenItemsPostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, users with at least one item
            userHiddenItemsPost.Seasons.Clear();
            userHiddenItemsPost.Users.Add(new TraktUser());
            act.ShouldNotThrow();
        }

        [Fact]
        public void TestTraktUserHiddenItemsPostHiddenAtSerialization()
        {
            DateTime hiddenAt = TestUtility.ParseUTCDateTime("2024-06-01T12:30:00.000Z");

            var post = new TraktUserHiddenItemsPost
            {
                Movies =
                [
                    new TraktUserHiddenItemsPostMovie
                    {
                        IDs = new TraktMovieIDs { Trakt = 1U },
                        HiddenAt = hiddenAt
                    }
                ],
                Shows =
                [
                    new TraktUserHiddenItemsPostShow
                    {
                        IDs = new TraktShowIDs { Trakt = 2U },
                        HiddenAt = hiddenAt,
                        Seasons =
                        [
                            new TraktUserHiddenItemsPostShowSeason
                            {
                                Number = 1,
                                HiddenAt = hiddenAt
                            }
                        ]
                    }
                ],
                Seasons =
                [
                    new TraktUserHiddenItemsPostSeason
                    {
                        IDs = new TraktSeasonIDs { Trakt = 3U },
                        HiddenAt = hiddenAt
                    }
                ]
            };

            string json = TestUtility.SerializeObject(post);
            json.ShouldContain("\"hidden_at\":\"2024-06-01T12:30:00Z\"");

            post.Movies[0].HiddenAt.ShouldBe(hiddenAt);
            post.Shows[0].HiddenAt.ShouldBe(hiddenAt);
            post.Shows[0].Seasons![0].HiddenAt.ShouldBe(hiddenAt);
            post.Seasons[0].HiddenAt.ShouldBe(hiddenAt);
        }

        [Fact]
        public async Task TestTraktUserHiddenItemsPostSerialization()
        {
            var post = new TraktUserHiddenItemsPost
            {
                Movies = [new TraktUserHiddenItemsPostMovie { HiddenAt = HiddenAt, Title = "Batman Begins", Year = 2005U, IDs = new TraktMovieIDs { Trakt = 1U } }],
                Shows =
                [
                    new TraktUserHiddenItemsPostShow
                    {
                        HiddenAt = HiddenAt,
                        Title = "Breaking Bad",
                        Year = 2008U,
                        IDs = new TraktShowIDs { Trakt = 1U },
                        Seasons = [new TraktUserHiddenItemsPostShowSeason { HiddenAt = HiddenAt, Number = 1U }]
                    }
                ],
                Seasons = [new TraktUserHiddenItemsPostSeason { HiddenAt = HiddenAt, Number = 1, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Users = [new TraktUser { Username = "sean", IDs = new TraktUserIDs { Slug = "sean" } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\hiddenitemspost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktUserHiddenItemsPostSerializationOmitsNullValues()
        {
            var post = new TraktUserHiddenItemsPost
            {
                Movies = [new TraktUserHiddenItemsPostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\hiddenitemspost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
