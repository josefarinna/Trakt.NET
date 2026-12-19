using System.Net;

namespace TraktNET.NotesModule
{
    public sealed class AddMovieNoteTests
    {
        private const string AddNoteUri = "notes";
        private const string Notes = "Watch this in IMAX!";
        private const bool Spoiler = true;
        private const TraktListPrivacy Privacy = TraktListPrivacy.Friends;

        [Theory]
        [InlineData(null, null, """{"notes":"Watch this in IMAX!","movie":{"title":"TRON: Legacy","year":2010,"ids":{"trakt":1,"slug":"tron-legacy-2010"}}}""")]
        [InlineData(Spoiler, null, """{"spoiler":true,"notes":"Watch this in IMAX!","movie":{"title":"TRON: Legacy","year":2010,"ids":{"trakt":1,"slug":"tron-legacy-2010"}}}""")]
        [InlineData(null, Privacy, """{"privacy":"friends","notes":"Watch this in IMAX!","movie":{"title":"TRON: Legacy","year":2010,"ids":{"trakt":1,"slug":"tron-legacy-2010"}}}""")]
        [InlineData(Spoiler, Privacy, """{"spoiler":true,"privacy":"friends","notes":"Watch this in IMAX!","movie":{"title":"TRON: Legacy","year":2010,"ids":{"trakt":1,"slug":"tron-legacy-2010"}}}""")]
        public async Task TestAddMovieNote(bool? spoiler, TraktListPrivacy? privacy, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Notes\\notepost.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddNoteUri, requestContent, responseContent);

            var movie = new TraktMovie
            {
                Title = "TRON: Legacy",
                Year = 2010,
                IDs = new TraktMovieIDs
                {
                    Trakt = 1U,
                    Slug = "tron-legacy-2010"
                }
            };

            TraktResponse<TraktNote> response = await client.Notes.AddMovieNoteAsync(movie, Notes, spoiler, privacy, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktNote note = response.Content;
            note.ID.ShouldBe(190U);
            note.Privacy.ShouldBe(TraktListPrivacy.Private);
            note.Spoiler.ShouldBe(false);
            note.CreatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2023-09-12T20:10:18.000Z"));
            note.UpdatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2023-09-12T20:10:56.000Z"));

            note.User.ShouldNotBeNull();
            note.User.Username.ShouldBe("justin");
            note.User.Private.ShouldBe(false);
            note.User.Name.ShouldBe("Justin Nemeth");
            note.User.VIP.ShouldBe(true);
            note.User.VIPEP.ShouldBe(false);

            note.User.IDs.ShouldNotBeNull();
            note.User.IDs.Slug.ShouldBe("justin");
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestAddMovieNoteThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, statusCode);

            var movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddMovieNoteAsync(movie, "Notes", cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestAddMovieNoteThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, HttpStatusCode.Created);
            var movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddMovieNoteAsync(null!, "Notes");
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddMovieNoteAsync(movie, null!);
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddMovieNoteAsync(movie, string.Empty);
            await act.ShouldThrowAsync<TraktPostValidationException>();
        }
    }
}
