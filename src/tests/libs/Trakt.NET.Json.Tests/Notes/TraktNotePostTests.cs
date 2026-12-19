namespace TraktNET.Json.Notes
{
    public sealed class TraktNotePostTests
    {
        [Fact]
        public void TestTraktNotePostValidate()
        {
            var notePost = new TraktNotePost();

            // Notes is null
            Action act = () => notePost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Notes is empty
            notePost.Notes = string.Empty;
            act.ShouldThrow<TraktPostValidationException>();

            // Notes is set, but no media object attached
            notePost.Notes = "Test note";
            act.ShouldThrow<TraktPostValidationException>();

            // Movie attached
            notePost.Movie = new TraktMovie();
            act.ShouldNotThrow();

            // Show attached
            notePost.Movie = null;
            notePost.Show = new TraktShow();
            act.ShouldNotThrow();

            // Season attached
            notePost.Show = null;
            notePost.Season = new TraktSeason();
            act.ShouldNotThrow();

            // Episode attached
            notePost.Season = null;
            notePost.Episode = new TraktEpisode();
            act.ShouldNotThrow();

            // Person attached
            notePost.Episode = null;
            notePost.Person = new TraktPerson();
            act.ShouldNotThrow();

            // List attached
            notePost.Person = null;
            notePost.List = new TraktList();
            act.ShouldNotThrow();

            // AttachedTo attached
            notePost.List = null;
            notePost.AttachedTo = new TraktNoteAttachedTo();
            act.ShouldNotThrow();

            // IgnoreCompleteValidation flag set
            notePost.AttachedTo = null;
            notePost.IgnoreCompleteValidation = true;
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktNotePostSerialization()
        {
            DateTime dateTime = TestUtility.ParseUTCDateTime("2024-06-01T12:30:00.000Z");

            var notePost = new TraktNotePost
            {
                AttachedTo = new TraktNoteAttachedTo
                {
                    Type = TraktNotesObjectType.Rating,
                    ID = 43453489UL,
                    WatchedAt = dateTime,
                    CollectedAt = dateTime,
                    RatedAt = dateTime,
                    Rating = 8
                },
                Spoiler = true,
                Privacy = TraktListPrivacy.Friends,
                Notes = "Watch this in IMAX!",
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1U } },
                Show = new TraktShow { IDs = new TraktShowIDs { Trakt = 2U } },
                Season = new TraktSeason { IDs = new TraktSeasonIDs { Trakt = 3U } },
                Episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 4U } },
                Person = new TraktPerson { IDs = new TraktPersonIDs { Trakt = 5U } },
                List = new TraktList { IDs = new TraktListIDs { Trakt = 6U } }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Notes\\notepost_request.json");
            TestUtility.SerializeObject(notePost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktNotePostSerializationOmitsNullValues()
        {
            var notePost = new TraktNotePost
            {
                Notes = "Watch this in IMAX!",
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1U } }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Notes\\notepost_request_minimal.json");
            TestUtility.SerializeObject(notePost).ShouldBe(expectedJson);
        }
    }
}
