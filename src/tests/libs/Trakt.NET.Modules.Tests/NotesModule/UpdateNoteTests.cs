using System.Net;

namespace TraktNET.NotesModule
{
    public sealed class UpdateNoteTests
    {
        private const ulong NoteID = 190UL;
        private readonly string UpdateNoteUri = $"notes/{NoteID}";
        private const string Notes = "Watch this in IMAX!";
        private const bool Spoiler = true;
        private const TraktListPrivacy Privacy = TraktListPrivacy.Friends;

        [Theory]
        [InlineData(null, null, """{"notes":"Watch this in IMAX!"}""")]
        [InlineData(Spoiler, null, """{"spoiler":true,"notes":"Watch this in IMAX!"}""")]
        [InlineData(null, Privacy, """{"privacy":"friends","notes":"Watch this in IMAX!"}""")]
        [InlineData(Spoiler, Privacy, """{"spoiler":true,"privacy":"friends","notes":"Watch this in IMAX!"}""")]
        public async Task TestUpdateNote(bool? spoiler, TraktListPrivacy? privacy, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Notes\\notepost.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(UpdateNoteUri);
            ModuleTestUtility.AddMockExpectationResponse(client, UpdateNoteUri, requestContent, responseContent);

            TraktResponse<TraktNote> response = await client.Notes.UpdateNoteAsync(NoteID, Notes, spoiler, privacy, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestUpdateNoteThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UpdateNoteUri, statusCode);

            Func<Task<TraktResponse<TraktNote>>> act = () => client.Notes.UpdateNoteAsync(NoteID, Notes, cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}
