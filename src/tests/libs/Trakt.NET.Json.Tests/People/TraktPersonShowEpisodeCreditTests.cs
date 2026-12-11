namespace TraktNET.Json.People
{
    public sealed class TraktPersonShowEpisodeCreditTests
    {
        [Fact]
        public void TestTraktPersonShowEpisodeCreditDefaultConstructor()
        {
            var credit = new TraktPersonShowEpisodeCredit();

            credit.Characters.ShouldBeNull();
            credit.Jobs.ShouldBeNull();
            credit.Episode.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktPersonShowEpisodeCreditsFromJson()
        {
            IReadOnlyList<TraktPersonShowEpisodeCredit>? credits = await TestUtility.DeserializeJsonListAsync<TraktPersonShowEpisodeCredit>("People\\personshowepisodecredits.json");

            credits.ShouldNotBeNull();
            credits.Count.ShouldBe(2);

            credits[0].Characters.ShouldNotBeNull();
            credits[0].Characters!.ShouldBe(["Walter White"]);
            credits[0].Jobs.ShouldNotBeNull();
            credits[0].Jobs!.Count.ShouldBe(2);
            credits[0].Jobs!["directing"].ShouldBe(["Director"]);
            credits[0].Jobs!["production"].ShouldBe(["Producer"]);
            credits[0].Episode.ShouldNotBeNull();
            credits[0].Episode!.Season.ShouldBe(2U);
            credits[0].Episode!.Number.ShouldBe(1U);
            credits[0].Episode!.Title.ShouldBe("Seven Thirty-Seven");
            credits[0].Episode!.IDs.ShouldNotBeNull();
            credits[0].Episode!.IDs!.Trakt.ShouldBe(73489U);
            credits[0].Episode!.IDs!.TVDB.ShouldBe(438136U);
            credits[0].Episode!.IDs!.IMDB.ShouldBe("tt1232244");
            credits[0].Episode!.IDs!.TMDB.ShouldBe(62092U);

            credits[1].Characters.ShouldNotBeNull();
            credits[1].Characters!.ShouldBeEmpty();
            credits[1].Jobs.ShouldNotBeNull();
            credits[1].Jobs!.Count.ShouldBe(1);
            credits[1].Jobs!["directing"].ShouldBe(["Director"]);
            credits[1].Episode.ShouldNotBeNull();
            credits[1].Episode!.Season.ShouldBe(5U);
            credits[1].Episode!.Number.ShouldBe(9U);
            credits[1].Episode!.Title.ShouldBe("Blood Money");
            credits[1].Episode!.IDs.ShouldNotBeNull();
            credits[1].Episode!.IDs!.Trakt.ShouldBe(73535U);
            credits[1].Episode!.IDs!.TVDB.ShouldBe(4560871U);
            credits[1].Episode!.IDs!.IMDB.ShouldBe("tt2301455");
            credits[1].Episode!.IDs!.TMDB.ShouldBe(62155U);
        }
    }
}
