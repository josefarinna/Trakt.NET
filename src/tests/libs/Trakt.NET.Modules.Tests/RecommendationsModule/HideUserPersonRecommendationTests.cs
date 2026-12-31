using System.Net;

namespace TraktNET.RecommendationsModule
{
    public sealed class HideUserPersonRecommendationTests
    {
        private const uint PersonID = 1U;
        private const string PersonSlug = "danny-boyle";
        private static readonly TraktPersonIDs PersonIDs = new()
        {
            Trakt = PersonID,
            Slug = PersonSlug
        };
        private static readonly string HidePersonRecommendationUri = $"recommendations/people/{PersonID}/hide";
        private static readonly string HidePersonRecommendationUriWithSlug = $"recommendations/people/{PersonSlug}/hide";

        [Fact]
        public async Task TestHidePersonRecommendationWithID()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUri);
            ModuleTestUtility.AddMockExpectationResponse(client, HidePersonRecommendationUri, null, HttpStatusCode.NoContent);

            TraktResponse response = await client.Recommendations.HidePersonRecommendationAsync(PersonID, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestHidePersonRecommendationWithSlug()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.HidePersonRecommendationAsync(PersonSlug, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestHidePersonRecommendationWithIDs()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.HidePersonRecommendationAsync(PersonIDs, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestHidePersonRecommendationWithPerson()
        {
            var person = new TraktPerson { IDs = PersonIDs };

            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUriWithSlug, HttpStatusCode.NoContent);
            TraktResponse response = await client.Recommendations.HidePersonRecommendationAsync(person, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiPersonNotFoundException))]
        public async Task TestHidePersonRecommendationWithIDThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUri, statusCode);

            Func<Task<TraktResponse>> act = () => client.Recommendations.HidePersonRecommendationAsync(PersonID, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }

        [Fact]
        public async Task TestHidePersonRecommendationWithIDsThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(HidePersonRecommendationUri, HttpStatusCode.NoContent);

            Func<Task<TraktResponse>> act = () => client.Recommendations.HidePersonRecommendationAsync(default(TraktPersonIDs)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Recommendations.HidePersonRecommendationAsync(default(TraktPersonMinimal)!, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentNullException>();

            act = () => client.Recommendations.HidePersonRecommendationAsync(new TraktPersonIDs(), TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Recommendations.HidePersonRecommendationAsync(0, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<ArgumentException>();

            act = () => client.Recommendations.HidePersonRecommendationAsync(string.Empty, TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }
    }
}

