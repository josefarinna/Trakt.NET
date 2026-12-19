using System.Net;

namespace TraktNET.NotesModule
{
    public sealed class AddRatedEpisodeNoteTests
    {
        private const string AddNoteUri = "notes";
        private const bool Spoiler = true;
        private const TraktListPrivacy Privacy = TraktListPrivacy.Friends;

        [Theory]
        [InlineData(null, null, """{"attached_to":{"type":"rating"},"notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(Spoiler, null, """{"attached_to":{"type":"rating"},"spoiler":true,"notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(null, Privacy, """{"attached_to":{"type":"rating"},"privacy":"friends","notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(Spoiler, Privacy, """{"attached_to":{"type":"rating"},"spoiler":true,"privacy":"friends","notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        public async Task TestAddRatedEpisodeNote(bool? spoiler, TraktListPrivacy? privacy, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Notes\\notepost.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri);
            ModuleTestUtility.AddMockExpectationResponse(client, AddNoteUri, requestContent, responseContent);

            var episode = new TraktEpisode
            {
                IDs = new TraktEpisodeIDs
                {
                    Trakt = 16U
                }
            };
            string notes = "I am the danger!";

            TraktResponse<TraktNote> response = await client.Notes.AddRatedEpisodeNoteAsync(episode, notes, spoiler, privacy, TestContext.Current.CancellationToken);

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
        public async Task TestAddRatedEpisodeNoteThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, statusCode);

            var episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddRatedEpisodeNoteAsync(episode, "Notes", cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestAddRatedEpisodeNoteThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, HttpStatusCode.Created);
            var episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddRatedEpisodeNoteAsync(null!, "Notes");
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Notes.AddRatedEpisodeNoteAsync(episode, null!);
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddRatedEpisodeNoteAsync(episode, string.Empty);
            await act.ShouldThrowAsync<TraktPostValidationException>();
        }
    }
}
