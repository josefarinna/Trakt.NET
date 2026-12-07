namespace TraktNET.Json.Lists
{
    public sealed class TraktCleanupReasonTests
    {
        [Fact]
        public void TestTraktCleanupReasonDefaultConstructor()
        {
            var reason = new TraktCleanupReason();

            reason.Type.ShouldBeNull();
            reason.Years.ShouldBeNull();
            reason.Source.ShouldBeNull();
            reason.Rating.ShouldBeNull();
            reason.Status.ShouldBeNull();
            reason.Seasons.ShouldBeNull();
            reason.Minutes.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktCleanupReasonsFromJson()
        {
            IReadOnlyList<TraktCleanupReason>? reasons = await TestUtility.DeserializeJsonListAsync<TraktCleanupReason>("Lists\\cleanupreasons.json");

            reasons.ShouldNotBeNull();
            reasons.Count.ShouldBe(5);

            reasons[0].Type.ShouldBe(TraktCleanupReasonType.Age);
            reasons[0].Years.ShouldBe(3U);
            reasons[0].Source.ShouldBeNull();
            reasons[0].Rating.ShouldBeNull();
            reasons[0].Status.ShouldBeNull();
            reasons[0].Seasons.ShouldBeNull();
            reasons[0].Minutes.ShouldBeNull();

            reasons[1].Type.ShouldBe(TraktCleanupReasonType.Rating);
            reasons[1].Years.ShouldBeNull();
            reasons[1].Source.ShouldBe("tmdb");
            reasons[1].Rating.ShouldBe(4.8f);
            reasons[1].Status.ShouldBeNull();
            reasons[1].Seasons.ShouldBeNull();
            reasons[1].Minutes.ShouldBeNull();

            reasons[2].Type.ShouldBe(TraktCleanupReasonType.Ended);
            reasons[2].Years.ShouldBeNull();
            reasons[2].Source.ShouldBeNull();
            reasons[2].Rating.ShouldBeNull();
            reasons[2].Status.ShouldBe(TraktShowStatus.Canceled);
            reasons[2].Seasons.ShouldBe(2U);
            reasons[2].Minutes.ShouldBeNull();

            reasons[3].Type.ShouldBe(TraktCleanupReasonType.Runtime);
            reasons[3].Years.ShouldBeNull();
            reasons[3].Source.ShouldBeNull();
            reasons[3].Rating.ShouldBeNull();
            reasons[3].Status.ShouldBeNull();
            reasons[3].Seasons.ShouldBeNull();
            reasons[3].Minutes.ShouldBe(210U);

            reasons[4].Type.ShouldBe(TraktCleanupReasonType.Taste);
            reasons[4].Years.ShouldBeNull();
            reasons[4].Source.ShouldBeNull();
            reasons[4].Rating.ShouldBeNull();
            reasons[4].Status.ShouldBeNull();
            reasons[4].Seasons.ShouldBeNull();
            reasons[4].Minutes.ShouldBeNull();
        }
    }
}

