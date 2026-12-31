using System.Net;

namespace TraktNET.RecommendationsModule
{
    public sealed class GetPeopleRecommendationsTests
    {
        private const string GetPeopleRecommendationsUri = "recommendations/people";

        [Fact]
        public async Task TestGetPeopleRecommendations()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Recommendations/recommended_people.json");
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetPeopleRecommendationsUri, responseContent);

            TraktResponse<TraktRecommendedPeople> response = await client.Recommendations.GetPeopleRecommendationsAsync(TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
            response.Headers.ShouldNotBeNull();
            response.TraktHeaders.ShouldNotBeNull();
            response.ContentHeaders.ShouldNotBeNull();

            response.Content.Source.ShouldBe(TraktPeopleRecommendationSource.Taste);
            response.Content.People.ShouldNotBeNull();
            response.Content.People.Count.ShouldBe(2);

            response.Content.People[0].Person.ShouldNotBeNull();
            response.Content.People[0].Person!.Name.ShouldBe("Danny Boyle");
            response.Content.People[0].Role.ShouldBe(TraktRecommendedPersonRole.Directing);
            response.Content.People[0].WatchedCount.ShouldBe(7U);
            response.Content.People[0].Titles.ShouldNotBeNull();
            response.Content.People[0].Titles!.Count.ShouldBe(2);

            response.Content.People[1].Person.ShouldNotBeNull();
            response.Content.People[1].Person!.Name.ShouldBe("Vince Gilligan");
            response.Content.People[1].Role.ShouldBe(TraktRecommendedPersonRole.Making);
            response.Content.People[1].WatchedCount.ShouldBe(0U);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestGetPeopleRecommendationsThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetPeopleRecommendationsUri, statusCode);

            Func<Task<TraktResponse<TraktRecommendedPeople>>> act = () => client.Recommendations.GetPeopleRecommendationsAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}

