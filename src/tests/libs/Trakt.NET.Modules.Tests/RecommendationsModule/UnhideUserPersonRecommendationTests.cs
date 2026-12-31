using System.Net;

namespace TraktNET.RecommendationsModule
{
    public sealed class UnhideUserPersonRecommendationTests
    {
        private const uint PersonID = 1U;
        private const string PersonSlug = "danny-boyle";
        private static readonly TraktPersonIDs PersonIDs = new()
        {
            Trakt = PersonID,
            Slug = PersonSlug
        };
        private static readonly string UnhidePersonRecommendationUri = $"recommendations/people/{PersonID}/hide";
        private static readonly string UnhidePersonRecommendationUriWithSlug = $"recommendations/people/{PersonSlug}/hide";

        [Fact]
        public async Task TestUnhidePersonRecommendationWithID()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, UnhidePersonRecommendationUri, null, HttpStatusCode.NoContent);

            TraktResponse response = await client.Recommendations.UnhidePersonRecommendationAsync(PersonID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestUnhidePersonRecommendationWithSlug()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.UnhidePersonRecommendationAsync(PersonSlug, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestUnhidePersonRecommendationWithIDs()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.UnhidePersonRecommendationAsync(PersonIDs, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestUnhidePersonRecommendationWithPerson()
        {
            var person = new TraktPerson { IDs = PersonIDs };

            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.UnhidePersonRecommendationAsync(person, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiPersonNotFoundException))]
        public async Task TestUnhidePersonRecommendationWithIDThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUri, statusCode);

            Func<Task<TraktResponse>> act = () => client.Recommendations.UnhidePersonRecommendationAsync(PersonID, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestUnhidePersonRecommendationWithIDsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(UnhidePersonRecommendationUri, HttpStatusCode.NoContent);

            Func<Task<TraktResponse>> act = () => client.Recommendations.UnhidePersonRecommendationAsync(default(TraktPersonIDs)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Recommendations.UnhidePersonRecommendationAsync(default(TraktPersonMinimal)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Recommendations.UnhidePersonRecommendationAsync(new TraktPersonIDs(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Recommendations.UnhidePersonRecommendationAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Recommendations.UnhidePersonRecommendationAsync(string.Empty, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }
    }
}

