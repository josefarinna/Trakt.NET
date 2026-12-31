namespace TraktNET.Json.Recommendations
{
    public sealed class TraktRecommendedPeopleTests
    {
        [Fact]
        public void TestTraktRecommendedPeopleConstructor()
        {
            var recommendedPeople = new TraktRecommendedPeople();
            recommendedPeople.Source.ShouldBeNull();
            recommendedPeople.People.ShouldBeNull();

            var recommendedPerson = new TraktRecommendedPerson();
            recommendedPerson.Person.ShouldBeNull();
            recommendedPerson.Role.ShouldBeNull();
            recommendedPerson.WatchedCount.ShouldBeNull();
            recommendedPerson.Titles.ShouldBeNull();

            var title = new TraktRecommendedPersonTitle();
            title.Type.ShouldBeNull();
            title.Movie.ShouldBeNull();
            title.Show.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktRecommendedPeopleFromJson()
        {
            TraktRecommendedPeople? response = await TestUtility.DeserializeJsonAsync<TraktRecommendedPeople>("Recommendations/recommended_people.json");

            response.ShouldNotBeNull();
            response.Source.ShouldBe(TraktPeopleRecommendationSource.Taste);
            response.People.ShouldNotBeNull();
            response.People.Count.ShouldBe(2);

            TraktRecommendedPerson first = response.People[0];
            first.Person.ShouldNotBeNull();
            first.Person.Name.ShouldBe("Danny Boyle");
            first.Person.IDs.ShouldNotBeNull();
            first.Person.IDs.Trakt.ShouldBe(1U);
            first.Role.ShouldBe(TraktRecommendedPersonRole.Directing);
            first.WatchedCount.ShouldBe(7U);
            first.Titles.ShouldNotBeNull();
            first.Titles.Count.ShouldBe(2);

            first.Titles[0].Type.ShouldBe(TraktPersonTitleType.Movie);
            first.Titles[0].Movie.ShouldNotBeNull();
            first.Titles[0].Movie!.Title.ShouldBe("Trainspotting");
            first.Titles[0].Movie!.Year.ShouldBe(1996U);
            first.Titles[0].Show.ShouldBeNull();

            first.Titles[1].Type.ShouldBe(TraktPersonTitleType.Show);
            first.Titles[1].Movie.ShouldBeNull();
            first.Titles[1].Show.ShouldNotBeNull();
            first.Titles[1].Show!.Title.ShouldBe("Trust");
            first.Titles[1].Show!.Year.ShouldBe(2018U);

            TraktRecommendedPerson second = response.People[1];
            second.Person.ShouldNotBeNull();
            second.Person.Name.ShouldBe("Vince Gilligan");
            second.Role.ShouldBe(TraktRecommendedPersonRole.Making);
            second.WatchedCount.ShouldBe(0U);
            second.Titles.ShouldNotBeNull();
            second.Titles.Count.ShouldBe(1);
            second.Titles[0].Type.ShouldBe(TraktPersonTitleType.Show);
            second.Titles[0].Show.ShouldNotBeNull();
            second.Titles[0].Show!.Title.ShouldBe("Breaking Bad");
        }
    }
}

