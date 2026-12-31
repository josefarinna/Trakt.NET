namespace TraktNET.Json.Recommendations
{
    public sealed class TraktAnticipatedMovieRecommendationTests
    {
        [Fact]
        public void TestTraktAnticipatedMovieRecommendationConstructor()
        {
            var item = new TraktAnticipatedMovieRecommendation();

            item.Movie.ShouldBeNull();
            item.Score.ShouldBeNull();
            item.Released.ShouldBeNull();
            item.FollowedPeople.ShouldBeNull();
            item.ToString().ShouldBe(string.Empty);
        }

        [Fact]
        public async Task TestTraktAnticipatedMovieRecommendationFromJson()
        {
            TraktAnticipatedMovieRecommendation? item = await TestUtility.DeserializeJsonAsync<TraktAnticipatedMovieRecommendation>("Recommendations/anticipatedmovierecommendation.json");

            item.ShouldNotBeNull();
            item.Movie.ShouldNotBeNull();
            item.Movie.Title.ShouldBe("Dune: Part Three");
            item.Movie.Year.ShouldBe(2026U);
            item.Movie.IDs.ShouldNotBeNull();
            item.Movie.IDs.Trakt.ShouldBe(1U);
            item.Movie.IDs.Slug.ShouldBe("dune-part-three-2026");
            item.Score.ShouldBe(0.82f);
#if NET7_0_OR_GREATER
            item.Released.ShouldBe(TestUtility.ParseDate("2027-03-12"));
#else
            item.Released.ShouldBe(TestUtility.ParseUTCDateTime("2027-03-12T00:00:00.000Z"));
#endif
            item.FollowedPeople.ShouldNotBeNull();
            item.FollowedPeople.Count.ShouldBe(1);
            item.FollowedPeople[0].Person.ShouldNotBeNull();
            item.FollowedPeople[0].Person!.Name.ShouldBe("Denis Villeneuve");
            item.FollowedPeople[0].Roles.ShouldBe([TraktFollowedPersonRole.Directing, TraktFollowedPersonRole.Writing]);
            item.ToString().ShouldBe(item.Movie.ToString());
        }

        [Fact]
        public void TestTraktAnticipatedMovieRecommendationToJson()
        {
            var item = new TraktAnticipatedMovieRecommendation
            {
                Movie = new TraktMovie
                {
                    Title = "Dune: Part Three",
                    Year = 2026U
                },
                Score = 0.75f,
                Released =
#if NET7_0_OR_GREATER
                    TestUtility.ParseDate("2027-03-12")
#else
                    TestUtility.ParseUTCDateTime("2027-03-12T00:00:00.000Z")
#endif
            };

            string json = TestUtility.SerializeObject(item);
            json.ShouldContain("\"title\":\"Dune: Part Three\"");
            json.ShouldContain("\"year\":2026");
            json.ShouldContain("\"score\":0.75");
            json.ShouldContain("\"released\":\"2027-03-12");
        }

        [Fact]
        public async Task TestTraktAnticipatedMovieRecommendationListFromJson()
        {
            IReadOnlyList<TraktAnticipatedMovieRecommendation>? items = await TestUtility.DeserializeJsonListAsync<TraktAnticipatedMovieRecommendation>("Recommendations/anticipatedmovierecommendations.json");

            items.ShouldNotBeNull();
            items.Count.ShouldBe(2);

            items[0].Movie.ShouldNotBeNull();
            items[0].Movie!.Title.ShouldBe("Dune: Part Three");
            items[0].Score.ShouldBe(0.82f);
#if NET7_0_OR_GREATER
            items[0].Released.ShouldBe(TestUtility.ParseDate("2027-03-12"));
#else
            items[0].Released.ShouldBe(TestUtility.ParseUTCDateTime("2027-03-12T00:00:00.000Z"));
#endif
            items[0].FollowedPeople.ShouldNotBeNull();
            items[0].FollowedPeople!.Count.ShouldBe(1);
            items[0].FollowedPeople![0].Person.ShouldNotBeNull();
            items[0].FollowedPeople![0].Person!.Name.ShouldBe("Denis Villeneuve");
            items[0].FollowedPeople![0].Roles.ShouldBe([TraktFollowedPersonRole.Directing, TraktFollowedPersonRole.Writing]);

            items[1].Movie.ShouldNotBeNull();
            items[1].Movie!.Title.ShouldBe("Blade Runner 2099");
            items[1].Score.ShouldBe(0.75f);
            items[1].Released.ShouldBeNull();
            items[1].FollowedPeople.ShouldNotBeNull();
            items[1].FollowedPeople.ShouldBeEmpty();
        }
    }
}
