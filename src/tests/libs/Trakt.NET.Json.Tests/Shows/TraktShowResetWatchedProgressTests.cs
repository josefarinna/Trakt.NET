namespace TraktNET.Json.Shows
{
    public sealed class TraktShowResetWatchedProgressTests
    {
        [Fact]
        public void TestTraktShowResetWatchedProgressDefaultConstructor()
        {
            var resetWatchedProgress = new TraktShowResetWatchedProgress();

            resetWatchedProgress.ResetAt.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktShowResetWatchedProgressFromJson()
        {
            TraktShowResetWatchedProgress? resetWatchedProgress = await TestUtility.DeserializeJsonAsync<TraktShowResetWatchedProgress>("Shows\\showresetwatchedprogress.json");

            resetWatchedProgress.ShouldNotBeNull();
            resetWatchedProgress.ResetAt.ShouldBe(TestUtility.ParseUTCDateTime("2024-09-23T19:08:15.000Z"));
        }

        [Fact]
        public async Task TestTraktShowResetWatchedProgressSerialization()
        {
            var resetWatchedProgress = new TraktShowResetWatchedProgress
            {
                ResetAt = new DateTime(2024, 9, 23, 19, 8, 15, DateTimeKind.Utc)
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Shows\\showresetwatchedprogress_request.json");
            TestUtility.SerializeObject(resetWatchedProgress).ShouldBe(expectedJson);
        }
    }
}
