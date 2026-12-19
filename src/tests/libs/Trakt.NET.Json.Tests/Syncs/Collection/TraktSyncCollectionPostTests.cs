namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncCollectionPostTests
    {
        [Fact]
        public void TestTraktSyncCollectionPostValidate()
        {
            var syncCollectionPost = new TraktSyncCollectionPost();

            // movies = null, shows = null, seasons = null, episodes = null
            Action act = () => syncCollectionPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = null, seasons = null, episodes = null
            syncCollectionPost.Movies = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = null, episodes = null
            syncCollectionPost.Shows = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = null
            syncCollectionPost.Seasons = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies = empty, shows = empty, seasons = empty, episodes = empty
            syncCollectionPost.Episodes = [];
            act.ShouldThrow<TraktPostValidationException>();

            // movies with at least one item, shows = empty, seasons = empty, episodes = empty
            syncCollectionPost.Movies.Add(new TraktSyncCollectionPostMovie());
            act.ShouldNotThrow();

            // movies = empty, shows with at least one item, seasons = empty, episodes = empty
            syncCollectionPost.Movies.Clear();
            syncCollectionPost.Shows.Add(new TraktSyncCollectionPostShow());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons with at least one item, episodes = empty
            syncCollectionPost.Shows.Clear();
            syncCollectionPost.Seasons.Add(new TraktSyncCollectionPostSeason());
            act.ShouldNotThrow();

            // movies = empty, shows = empty, seasons = empty, episodes with at least one item
            syncCollectionPost.Seasons.Clear();
            syncCollectionPost.Episodes.Add(new TraktSyncCollectionPostEpisode());
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSyncCollectionPostSerialization()
        {
            var post = new TraktSyncCollectionPost
            {
                Movies =
                [
                    new TraktSyncCollectionPostMovie
                    {
                        CollectedAt = new DateTime(2014, 9, 1, 9, 10, 11, DateTimeKind.Utc),
                        Title = "Batman Begins",
                        Year = 2005U,
                        IDs = new TraktMovieIDs { Trakt = 1U },
                        MediaType = TraktMediaType.Bluray,
                        Resolution = TraktMediaResolution.UHD4k,
                        Audio = TraktMediaAudio.DolbyTrueHD,
                        AudioChannels = TraktMediaAudioChannel.Channels71,
                        HDR = TraktMediaHDR.HDR10,
                        ThreeDimensional = false
                    }
                ],
                Shows =
                [
                    new TraktSyncCollectionPostShow
                    {
                        Title = "Breaking Bad",
                        Year = 2008U,
                        IDs = new TraktShowIDs { Trakt = 1U },
                        Seasons =
                        [
                            new TraktSyncCollectionPostShowSeason
                            {
                                Number = 1,
                                Episodes = [new TraktSyncCollectionPostShowEpisode { Number = 1, CollectedAt = TraktCollectedAt.Released, MediaType = TraktMediaType.Digital }]
                            }
                        ]
                    }
                ],
                Seasons = [new TraktSyncCollectionPostSeason { CollectedAt = TraktCollectedAt.Unknown, IDs = new TraktSeasonIDs { Trakt = 61430U } }],
                Episodes = [new TraktSyncCollectionPostEpisode { CollectedAt = TraktCollectedAt.Now, IDs = new TraktEpisodeIDs { Trakt = 73640U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Collection\\synccollectionpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSyncCollectionPostSerializationOmitsNullValues()
        {
            var post = new TraktSyncCollectionPost
            {
                Movies = [new TraktSyncCollectionPostMovie { IDs = new TraktMovieIDs { Trakt = 1U } }]
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Syncs\\Collection\\synccollectionpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
