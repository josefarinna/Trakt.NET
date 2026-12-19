using System.Net;

namespace TraktNET.NotesModule
{
    public sealed class AddCollectionShowNoteTests
    {
        private const string AddNoteUri = "notes";
        private const bool Spoiler = true;
        private const TraktListPrivacy Privacy = TraktListPrivacy.Friends;

        [Theory]
        [InlineData(null, null, """{"attached_to":{"type":"collection"},"notes":"Welcome to Pollos Hermanos!","show":{"title":"Breaking Bad","ids":{"trakt":1,"slug":"breaking-bad"}}}""")]
        [InlineData(Spoiler, null, """{"attached_to":{"type":"collection"},"spoiler":true,"notes":"Welcome to Pollos Hermanos!","show":{"title":"Breaking Bad","ids":{"trakt":1,"slug":"breaking-bad"}}}""")]
        [InlineData(null, Privacy, """{"attached_to":{"type":"collection"},"privacy":"friends","notes":"Welcome to Pollos Hermanos!","show":{"title":"Breaking Bad","ids":{"trakt":1,"slug":"breaking-bad"}}}""")]
        [InlineData(Spoiler, Privacy, """{"attached_to":{"type":"collection"},"spoiler":true,"privacy":"friends","notes":"Welcome to Pollos Hermanos!","show":{"title":"Breaking Bad","ids":{"trakt":1,"slug":"breaking-bad"}}}""")]
        public async Task TestAddCollectionShowNote(bool? spoiler, TraktListPrivacy? privacy, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Notes\\notepost.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddNoteUri, requestContent, responseContent);

            var show = new TraktShow
            {
                Title = "Breaking Bad",
                IDs = new TraktShowIDs
                {
                    Trakt = 1U,
                    Slug = "breaking-bad"
                }
            };
            string notes = "Welcome to Pollos Hermanos!";

            TraktResponse<TraktNote> response = await client.Notes.AddCollectionShowNoteAsync(show, notes, spoiler, privacy, TestContext.Current.CancellationToken);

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
        public async Task TestAddCollectionShowNoteThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, statusCode);

            var show = new TraktShow { IDs = new TraktShowIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddCollectionShowNoteAsync(show, "Notes", cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestAddCollectionShowNoteThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, HttpStatusCode.Created);
            var show = new TraktShow { IDs = new TraktShowIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddCollectionShowNoteAsync(null!, "Notes");
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Notes.AddCollectionShowNoteAsync(show, null!);
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddCollectionShowNoteAsync(show, string.Empty);
            await act.ShouldThrowAsync<TraktPostValidationException>();
        }
    }
}
