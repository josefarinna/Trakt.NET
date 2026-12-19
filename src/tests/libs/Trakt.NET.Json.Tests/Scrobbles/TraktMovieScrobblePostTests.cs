namespace TraktNET.Scrobbles
{
    public sealed class TraktMovieScrobblePostTests
    {
        [Fact]
        public void TestTraktMovieScrobblePostValidate()
        {
            var movieScrobblePost = new TraktMovieScrobblePost { Progress = 0 };

            // Movie = null, Progress = 0
            Action act = () => movieScrobblePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Movie Ids = null, Progress = 0
            movieScrobblePost.Movie = new TraktMovie();
            act.ShouldThrow<TraktPostValidationException>();

            // Movie IDs have no valid id, Progress = 0
            movieScrobblePost.Movie = new TraktMovie { IDs = new TraktMovieIDs() };
            act.ShouldThrow<TraktPostValidationException>();

            // Movie valid, Progress not valid
            movieScrobblePost.Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1 } };
            movieScrobblePost.Progress = -0.1f;
            act.ShouldThrow<TraktPostValidationException>();

            // Movie valid, Progress not valid
            movieScrobblePost.Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1 } };
            movieScrobblePost.Progress = 100.1f;
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            movieScrobblePost.Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1 } };
            movieScrobblePost.Progress = 0;
            act.ShouldNotThrow();

            // valid
            movieScrobblePost.Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1 } };
            movieScrobblePost.Progress = 100;
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktMovieScrobblePostSerialization()
        {
            var movieScrobblePost = new TraktMovieScrobblePost
            {
                Movie = new TraktMovie
                {
                    Title = "Guardians of the Galaxy",
                    Year = 2014U,
                    IDs = new TraktMovieIDs
                    {
                        Trakt = 28U,
                        Slug = "guardians-of-the-galaxy-2014",
                        IMDB = "tt2015381",
                        TMDB = 118340U
                    }
                },
                Progress = 1.25f,
                AppVersion = "1.0",
                AppDate = "2014-09-22"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Scrobbles\\moviescrobblepost_request.json");
            TestUtility.SerializeObject(movieScrobblePost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktMovieScrobblePostSerializationOmitsNullValues()
        {
            var movieScrobblePost = new TraktMovieScrobblePost
            {
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 28U } },
                Progress = 1.25f
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Scrobbles\\moviescrobblepost_request_minimal.json");
            TestUtility.SerializeObject(movieScrobblePost).ShouldBe(expectedJson);
        }
    }
}
