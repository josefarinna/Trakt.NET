using System.Net;

namespace TraktNET.CommentsModule
{
    public sealed class PostCommentReplyTests
    {
        private static readonly string PostCommentReplyUri = $"comments/{CommentID}/replies";
        private const uint CommentID = 190U;
        private const string CommentText = "one two three four five reply";
        private const bool Spoiler = true;

        [Theory]
        [InlineData(null, false, """{"comment":"one two three four five reply"}""")]
        [InlineData(Spoiler, false, """{"comment":"one two three four five reply","spoiler":true}""")]
        [InlineData(null, true, """{"comment":"one two three four five reply","gif":{"url":"https://static.klipy.com/test.gif","slug":"test-gif"}}""")]
        [InlineData(Spoiler, true, """{"comment":"one two three four five reply","spoiler":true,"gif":{"url":"https://static.klipy.com/test.gif","slug":"test-gif"}}""")]
        public async Task TestPostCommentReply(bool? containsSpoiler, bool withGif, string requestContent)
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Comments\\commentpostresponse.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(PostCommentReplyUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PostCommentReplyUri, requestContent, responseContent);

            TraktCommentGif? gif = withGif ? new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" } : null;

            TraktResponse<TraktCommentPostResponse> response = await client.Comments.PostCommentReplyAsync(CommentID, CommentText, containsSpoiler, gif, TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktCommentPostResponse responseValue = response.Content;

            responseValue.ID.ShouldBe(76957U);
            responseValue.ParentID.ShouldBe(1234U);
            responseValue.CreatedAt.ShouldBe(TestUtility.ParseUTCDateTime("2016-04-01T12:44:40Z"));
            responseValue.Comment.ShouldBe("I hate they made The flash a kids show. Could else be much better. And with a better flash offcourse.");
            responseValue.Spoiler.ShouldBe(false);
            responseValue.Review.ShouldBe(false);
            responseValue.Replies.ShouldBe(1U);
            responseValue.Likes.ShouldBe(2U);

            responseValue.UserStats.ShouldNotBeNull();
            responseValue.UserStats.Rating.ShouldBe(8U);
            responseValue.UserStats.PlayCount.ShouldBe(1U);
            responseValue.UserStats.CompletedCount.ShouldBe(1U);

            responseValue.User.ShouldNotBeNull();
            responseValue.User.Username.ShouldBe("sean");
            responseValue.User.Private.ShouldBe(false);
            responseValue.User.Name.ShouldBe("Sean Rudford");
            responseValue.User.VIP.ShouldBe(true);
            responseValue.User.VIPEP.ShouldBe(true);

            responseValue.Sharing.ShouldNotBeNull();
            responseValue.Sharing.Twitter.ShouldBe(true);
            responseValue.Sharing.Tumblr.ShouldBe(true);
        }

        [Fact]
        public async Task TestPostCommentReplyWithPostModel()
        {
            string responseContent = await TestUtility.GetJsonFileContentAsync("Comments\\commentpostresponse.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(PostCommentReplyUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PostCommentReplyUri, """{"comment":"one two three four five reply","spoiler":true,"gif":{"url":"https://static.klipy.com/test.gif","slug":"test-gif"}}""", responseContent);

            var postModel = new TraktCommentReplyPost
            {
                Comment = CommentText,
                Spoiler = Spoiler,
                Gif = new TraktCommentGif
                {
                    Url = "https://static.klipy.com/test.gif",
                    Slug = "test-gif"
                }
            };

            TraktResponse<TraktCommentPostResponse> response = await client.Comments.PostCommentReplyAsync(CommentID, postModel, cancellationToken: TestContext.Current.CancellationToken);

            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiCommentNotFoundException))]
        public async Task TestPostCommentReplyThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PostCommentReplyUri, statusCode);

            Func<Task<TraktResponse<TraktCommentPostResponse>>> act = () => client.Comments.PostCommentReplyAsync(CommentID, CommentText, cancellationToken: TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}
