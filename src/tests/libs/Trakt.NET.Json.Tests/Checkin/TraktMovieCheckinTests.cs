namespace TraktNET.Json.Checkin
{
    public sealed class TraktMovieCheckinTests
    {
        [Fact]
        public void TestTraktMovieCheckinConstructor()
        {
            var movieCheckin = new TraktMovieCheckin
            {
                Movie = new TraktMovie()
            };

            movieCheckin.Sharing.ShouldBeNull();
            movieCheckin.Message.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktMovieCheckinFromJson()
        {
            TraktMovieCheckin? movieCheckin = await TestUtility.DeserializeJsonAsync<TraktMovieCheckin>("Checkin\\checkinmovie.json");

            movieCheckin.ShouldNotBeNull();

            movieCheckin.Movie.ShouldNotBeNull();
            movieCheckin.Movie.Title.ShouldBe("Guardians of the Galaxy");
            movieCheckin.Movie.Year.ShouldBe(2014U);
            movieCheckin.Movie.IDs.ShouldNotBeNull();
            movieCheckin.Movie.IDs.Trakt.ShouldBe(28U);
            movieCheckin.Movie.IDs.Slug.ShouldBe("guardians-of-the-galaxy-2014");
            movieCheckin.Movie.IDs.IMDB.ShouldBe("tt2015381");
            movieCheckin.Movie.IDs.TMDB.ShouldBe(118340U);

            movieCheckin.Sharing.ShouldNotBeNull();
            movieCheckin.Sharing.Twitter.ShouldBe(true);
            movieCheckin.Sharing.Tumblr.ShouldBe(false);

            movieCheckin.Message.ShouldBe("Guardians of the Galaxy FTW!");
        }

        [Fact]
        public async Task TestTraktMovieCheckinSerialization()
        {
            var movieCheckin = new TraktMovieCheckin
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
                Sharing = new TraktConnections { Twitter = true, Tumblr = false },
                Message = "Guardians of the Galaxy FTW!"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Checkin\\checkinmovie.json");
            TestUtility.SerializeObject(movieCheckin).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktMovieCheckinSerializationOmitsNullValues()
        {
            var movieCheckin = new TraktMovieCheckin
            {
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 28U } }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Checkin\\checkinmovie_request_minimal.json");
            TestUtility.SerializeObject(movieCheckin).ShouldBe(expectedJson);
        }
    }
}
