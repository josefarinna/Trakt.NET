using System.Net;

namespace TraktNET.NotesModule
{
    public sealed class AddEpisodeNoteTests
    {
        private const string AddNoteUri = "notes";
        private const bool Spoiler = true;
        private const TraktListPrivacy Privacy = TraktListPrivacy.Friends;

        [Theory]
        [InlineData(null, null, """{"notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(Spoiler, null, """{"spoiler":true,"notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(null, Privacy, """{"privacy":"friends","notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        [InlineData(Spoiler, Privacy, """{"spoiler":true,"privacy":"friends","notes":"I am the danger!","episode":{"ids":{"trakt":16}}}""")]
        public async Task TestAddEpisodeNote(bool? spoiler, TraktListPrivacy? privacy, string requestContent)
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

            TraktResponse<TraktNote> response = await client.Notes.AddEpisodeNoteAsync(episode, notes, spoiler, privacy, TestContext.Current.CancellationToken);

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
        public async Task TestAddEpisodeNoteThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, statusCode);

            var episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddEpisodeNoteAsync(episode, "Notes", cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestAddEpisodeNoteThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(AddNoteUri, HttpStatusCode.Created);
            var episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 1U } };

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.AddEpisodeNoteAsync(null!, "Notes");
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddEpisodeNoteAsync(episode, null!);
            await act.ShouldThrowAsync<TraktPostValidationException>();

            act = () => client.Notes.AddEpisodeNoteAsync(episode, string.Empty);
            await act.ShouldThrowAsync<TraktPostValidationException>();
        }
    }
}
