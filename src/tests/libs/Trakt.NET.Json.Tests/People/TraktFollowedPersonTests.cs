namespace TraktNET.Json.People
{
    public sealed class TraktFollowedPersonTests
    {
        [Fact]
        public void TestTraktFollowedPersonConstructor()
        {
            var followedPerson = new TraktFollowedPerson();

            followedPerson.FollowedAt.ShouldBeNull();
            followedPerson.Person.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktFollowedPersonFromJson()
        {
            TraktFollowedPerson? followedPerson = await TestUtility.DeserializeJsonAsync<TraktFollowedPerson>("People/followed_person.json");

            followedPerson.ShouldNotBeNull();
            followedPerson.FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-28T16:08:56.000Z"));

            followedPerson.Person.ShouldNotBeNull();
            followedPerson.Person.Name.ShouldBe("Danny Boyle");
            followedPerson.Person.IDs.ShouldNotBeNull();
            followedPerson.Person.IDs.Trakt.ShouldBe(1U);
            followedPerson.Person.IDs.Slug.ShouldBe("danny-boyle");
            followedPerson.Person.IDs.IMDB.ShouldBe("nm0000965");
            followedPerson.Person.IDs.TMDB.ShouldBe(2034U);
        }

        [Fact]
        public async Task TestTraktFollowedPeopleFromJsonArray()
        {
            IReadOnlyList<TraktFollowedPerson>? followedPeople = await TestUtility.DeserializeJsonListAsync<TraktFollowedPerson>("People/followed_people.json");

            followedPeople.ShouldNotBeNull();
            followedPeople.Count.ShouldBe(2);

            followedPeople[0].FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-28T16:08:56.000Z"));
            followedPeople[0].Person.ShouldNotBeNull();
            followedPeople[0].Person!.Name.ShouldBe("Danny Boyle");

            followedPeople[1].FollowedAt.ShouldBe(TestUtility.ParseUTCDateTime("2026-12-27T10:30:00.000Z"));
            followedPeople[1].Person.ShouldNotBeNull();
            followedPeople[1].Person!.Name.ShouldBe("Bryan Cranston");
        }
    }
}

