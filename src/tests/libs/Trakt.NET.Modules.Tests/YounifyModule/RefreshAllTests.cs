using System.Net;
using Shouldly;
using Xunit;

namespace TraktNET.YounifyModule
{
    public sealed class RefreshAllTests
    {
        private const string ServiceID = "netflix";
        private static readonly string RefreshAllTrueUri = $"younify/users/refresh/{ServiceID}/true";
        private static readonly string RefreshAllFalseUri = $"younify/users/refresh/{ServiceID}/false";

        [Theory]
        [InlineData(null, null, null)]
        [InlineData(false, null, null)]
        [InlineData(null, true, """{"skip_sync":true}""")]
        [InlineData(false, true, """{"skip_sync":true}""")]
        public async Task TestRefreshAll(bool? allData, bool? skipSync, string? requestContent)
        {
            string requestUri = allData == false ? RefreshAllFalseUri : RefreshAllTrueUri;
            TraktYounifyRefreshPost? post = skipSync.HasValue ? new TraktYounifyRefreshPost { SkipSync = skipSync } : null;

            TraktClient client = ModuleTestUtility.GetOAuthClient(requestUri);
            ModuleTestUtility.AddMockExpectationResponse(client, requestUri, requestContent, HttpStatusCode.Created);

            TraktResponse response = allData.HasValue
                ? await client.Younify.RefreshAllAsync(ServiceID, allData.Value, post, TestContext.Current.CancellationToken)
                : await client.Younify.RefreshAllAsync(ServiceID, post: post, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Fact]
        public async Task TestRefreshAllThrowsArgumentException()
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAllTrueUri, HttpStatusCode.OK);

            Func<Task<TraktResponse>> act = () => client.Younify.RefreshAllAsync(string.Empty, cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();

            act = () => client.Younify.RefreshAllAsync("   ", cancellationToken: TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<TraktRequestValidationException>();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestRefreshAllThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(RefreshAllTrueUri, statusCode);

            Func<Task<TraktResponse>> act = () => client.Younify.RefreshAllAsync(ServiceID, cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}
