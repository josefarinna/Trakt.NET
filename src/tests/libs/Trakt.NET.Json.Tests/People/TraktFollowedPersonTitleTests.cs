namespace TraktNET.Json.People
{
    public sealed class TraktFollowedPersonTitleTests
    {
        [Fact]
        public void TestTraktFollowedPersonTitleConstructor()
        {
            var title = new TraktFollowedPersonTitle();

            title.Type.ShouldBeNull();
            title.Movie.ShouldBeNull();
            title.Show.ShouldBeNull();
            title.People.ShouldBeNull();

            var credit = new TraktFollowedPersonTitleCredit();

            credit.Person.ShouldBeNull();
            credit.Roles.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktFollowedPersonTitlesFromJsonArray()
        {
            IReadOnlyList<TraktFollowedPersonTitle>? titles = await TestUtility.DeserializeJsonListAsync<TraktFollowedPersonTitle>("People/followed_people_titles.json");

            titles.ShouldNotBeNull();
            titles.Count.ShouldBe(2);

            TraktFollowedPersonTitle movieTitle = titles[0];
            movieTitle.Type.ShouldBe(TraktPersonTitleType.Movie);
            movieTitle.Movie.ShouldNotBeNull();
            movieTitle.Movie.Title.ShouldBe("Antarctica");
            movieTitle.Movie.Year.ShouldBeNull();
            movieTitle.Movie.IDs.ShouldNotBeNull();
            movieTitle.Movie.IDs.Trakt.ShouldBe(3U);
            movieTitle.Movie.IDs.Slug.ShouldBe("antarctica");
            movieTitle.Show.ShouldBeNull();

            movieTitle.People.ShouldNotBeNull();
            movieTitle.People.Count.ShouldBe(1);
            movieTitle.People[0].Person.ShouldNotBeNull();
            movieTitle.People[0].Person!.Name.ShouldBe("Danny Boyle");
            movieTitle.People[0].Roles.ShouldNotBeNull();
            movieTitle.People[0].Roles!.ShouldBe([TraktFollowedPersonRole.Directing, TraktFollowedPersonRole.Writing]);

            TraktFollowedPersonTitle showTitle = titles[1];
            showTitle.Type.ShouldBe(TraktPersonTitleType.Show);
            showTitle.Movie.ShouldBeNull();
            showTitle.Show.ShouldNotBeNull();
            showTitle.Show.Title.ShouldBe("Upcoming Drama");
            showTitle.Show.Year.ShouldBe(2027U);
            showTitle.Show.IDs.ShouldNotBeNull();
            showTitle.Show.IDs.Trakt.ShouldBe(42U);
            showTitle.Show.IDs.Slug.ShouldBe("upcoming-drama");

            showTitle.People.ShouldNotBeNull();
            showTitle.People.Count.ShouldBe(1);
            showTitle.People[0].Person.ShouldNotBeNull();
            showTitle.People[0].Person!.Name.ShouldBe("Bryan Cranston");
            showTitle.People[0].Roles.ShouldNotBeNull();
            showTitle.People[0].Roles!.ShouldBe([TraktFollowedPersonRole.Acting, TraktFollowedPersonRole.Creating]);
        }
    }
}

