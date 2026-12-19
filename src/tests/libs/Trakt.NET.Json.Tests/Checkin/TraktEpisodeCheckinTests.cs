namespace TraktNET.Json.Checkin
{
    public sealed class TraktEpisodeCheckinTests
    {
        [Fact]
        public void TestTraktEpisodeCheckinConstructor()
        {
            var episodeCheckin = new TraktEpisodeCheckin
            {
                Episode = new TraktEpisode()
            };

            episodeCheckin.Show.ShouldBeNull();
            episodeCheckin.Sharing.ShouldBeNull();
            episodeCheckin.Message.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktEpisodeCheckinFromJsonMinimal()
        {
            TraktEpisodeCheckin? episodeCheckin = await TestUtility.DeserializeJsonAsync<TraktEpisodeCheckin>("Checkin\\checkinepisode_minimal.json");

            episodeCheckin.ShouldNotBeNull();

            episodeCheckin.Episode.ShouldNotBeNull();
            episodeCheckin.Episode.IDs.ShouldNotBeNull();
            episodeCheckin.Episode.IDs.Trakt.ShouldBe(16U);

            episodeCheckin.Message.ShouldBe("I'm the one who knocks!");

            episodeCheckin.Sharing.ShouldNotBeNull();
            episodeCheckin.Sharing.Twitter.ShouldBe(true);
            episodeCheckin.Sharing.Tumblr.ShouldBe(false);

            episodeCheckin.Show.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktEpisodeCheckinFromJsonFull()
        {
            TraktEpisodeCheckin? episodeCheckin = await TestUtility.DeserializeJsonAsync<TraktEpisodeCheckin>("Checkin\\checkinepisode.json");

            episodeCheckin.ShouldNotBeNull();

            episodeCheckin.Show.ShouldNotBeNull();
            episodeCheckin.Show.Title.ShouldBe("Breaking Bad");
            episodeCheckin.Show.Year.ShouldBe(2008U);
            episodeCheckin.Show.IDs.ShouldNotBeNull();
            episodeCheckin.Show.IDs.Trakt.ShouldBe(1U);
            episodeCheckin.Show.IDs.TVDB.ShouldBe(81189U);

            episodeCheckin.Episode.ShouldNotBeNull();
            episodeCheckin.Episode.Season.ShouldBe(1U);
            episodeCheckin.Episode.Number.ShouldBe(1U);

            episodeCheckin.Sharing.ShouldNotBeNull();
            episodeCheckin.Sharing.Twitter.ShouldBe(true);
            episodeCheckin.Sharing.Tumblr.ShouldBe(false);

            episodeCheckin.Message.ShouldBe("I'm the one who knocks!");
        }

        [Fact]
        public async Task TestTraktEpisodeCheckinSerialization()
        {
            var episodeCheckin = new TraktEpisodeCheckin
            {
                Episode = new TraktEpisode { Season = 1U, Number = 1U },
                Show = new TraktShow
                {
                    Title = "Breaking Bad",
                    Year = 2008U,
                    IDs = new TraktShowIDs { Trakt = 1U, TVDB = 81189U }
                },
                Sharing = new TraktConnections { Twitter = true, Tumblr = false },
                Message = "I'm the one who knocks!"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Checkin\\checkinepisode.json");
            TestUtility.SerializeObject(episodeCheckin).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktEpisodeCheckinSerializationOmitsNullValues()
        {
            var episodeCheckin = new TraktEpisodeCheckin
            {
                Episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 16U } }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Checkin\\checkinepisode_request_minimal.json");
            TestUtility.SerializeObject(episodeCheckin).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestTraktEpisodeCheckinValidate()
        {
            var episodeCheckin = new TraktEpisodeCheckin { Episode = null! };
            Action act = () => episodeCheckin.Validate();
            act.ShouldThrow<ArgumentException>();

            // episode without IDs, season and number
            episodeCheckin.Episode = new TraktEpisode();
            act.ShouldThrow<TraktPostValidationException>();

            // episode with empty IDs
            episodeCheckin.Episode = new TraktEpisode { IDs = new TraktEpisodeIDs() };
            act.ShouldThrow<TraktPostValidationException>();

            // episode with IDs
            episodeCheckin.Episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 16U } };
            act.ShouldNotThrow();

            // episode with season and number, without show
            episodeCheckin.Episode = new TraktEpisode { Season = 1U, Number = 1U };
            act.ShouldThrow<TraktPostValidationException>();

            // episode with season and number, show without IDs
            episodeCheckin.Show = new TraktShow { Title = "Breaking Bad" };
            act.ShouldThrow<TraktPostValidationException>();

            // episode with season and number, show with empty IDs
            episodeCheckin.Show = new TraktShow { IDs = new TraktShowIDs() };
            act.ShouldThrow<TraktPostValidationException>();

            // episode with season and number, show with IDs
            episodeCheckin.Show = new TraktShow { IDs = new TraktShowIDs { Trakt = 1U } };
            act.ShouldNotThrow();

            // episode with season, without number, show with IDs
            episodeCheckin.Episode = new TraktEpisode { Season = 1U };
            act.ShouldThrow<TraktPostValidationException>();

            // episode with number, without season, show with IDs
            episodeCheckin.Episode = new TraktEpisode { Number = 1U };
            act.ShouldThrow<TraktPostValidationException>();
        }
    }
}
