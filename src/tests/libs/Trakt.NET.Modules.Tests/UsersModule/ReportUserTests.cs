using System.Net;

namespace TraktNET.UsersModule
{
    public sealed class ReportUserTests
    {
        private const string ReportUserUri = $"users/{Username}/report";
        private const string Username = "sean";
        private const TraktReason Reason = TraktReason.Spam;

        [Theory]
        [InlineData(null, "General\\reportpost_request_minimal.json")]
        [InlineData("This is spam.", "General\\reportpost.json")]
        public async Task TestReportUser(string? message, string requestContentFile)
        {
            string requestContent = await TestUtility.GetMinifiedJsonFileContentAsync(requestContentFile);

            TraktClient client = ModuleTestUtility.GetOAuthClient(ReportUserUri);
            ModuleTestUtility.AddMockExpectationResponse(client, ReportUserUri, requestContent, HttpStatusCode.NoContent);

            TraktResponse response = await client.Users.ReportUserAsync(Username, Reason, message, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiNotFoundException))]
        public async Task TestReportUserThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(ReportUserUri, statusCode);

            Func<Task<TraktResponse>> act = () => client.Users.ReportUserAsync(Username, Reason, cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}
