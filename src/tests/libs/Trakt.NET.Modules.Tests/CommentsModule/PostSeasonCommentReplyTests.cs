using System.Net;

namespace TraktNET.CommentsModule
{
    public sealed class PostSeasonCommentReplyTests
    {
        private const string PostSeasonCommentUri = $"comments";
        private const string CommentText = "one two three four five reply";
        private readonly TraktSeasonCommentPost movieCommentPost = new()
        {
            Season = new TraktSeason { IDs = new TraktSeasonIDs { Trakt = 73640U } },
            Comment = CommentText
        };

        [Theory]
        [InlineData(null, false, false, """{"season":{"ids":{"trakt":73640}},"comment":"one two three four five reply"}""")]
        [InlineData(true, false, false, """{"season":{"ids":{"trakt":73640}},"comment":"one two three four five reply","spoiler":true}""")]
        [InlineData(null, true, false, """{"season":{"ids":{"trakt":73640}},"comment":"one two three four five reply","gif":{"url":"https://static.klipy.com/test.gif","slug":"test-gif"}}""")]
        [InlineData(null, false, true, """{"season":{"ids":{"trakt":73640}},"comment":"one two three four five reply","sharing":{"twitter":true,"tumblr":true}}""")]
        [InlineData(true, true, true, """{"season":{"ids":{"trakt":73640}},"comment":"one two three four five reply","spoiler":true,"gif":{"url":"https://static.klipy.com/test.gif","slug":"test-gif"},"sharing":{"twitter":true,"tumblr":true}}""")]
        public async Task TestPostSeasonComment(bool? spoiler, bool withGif, bool withSharing, string requestContent)
        {
            var seasonCommentPost = new TraktSeasonCommentPost
            {
                Season = new TraktSeason { IDs = new TraktSeasonIDs { Trakt = 73640U } },
                Comment = CommentText,
                Spoiler = spoiler,
                Gif = withGif ? new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" } : null,
                Sharing = withSharing ? new TraktConnections { Twitter = true, Tumblr = true } : null
            };

            string responseContent = await TestUtility.GetJsonFileContentAsync("Comments\\commentpostresponse.json");

            TraktClient client = ModuleTestUtility.GetOAuthClient(PostSeasonCommentUri);
            ModuleTestUtility.AddMockExpectationResponse(client, PostSeasonCommentUri, requestContent, responseContent);

            TraktResponse<TraktCommentPostResponse> response = await client.Comments.PostSeasonCommentAsync(seasonCommentPost, TestContext.Current.CancellationToken);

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

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiCommentNotFoundException))]
        public async Task TestPostSeasonCommentThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(PostSeasonCommentUri, statusCode);

            Func<Task<TraktResponse<TraktCommentPostResponse>>> act = () => client.Comments.PostSeasonCommentAsync(movieCommentPost, TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldNotBeNull();
        }
    }
}
