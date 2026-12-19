namespace TraktNET.Json.Comments
{
    public sealed class TraktCommentUpdatePostTests
    {
        [Fact]
        public void TestTraktCommentUpdatePostValidate()
        {
#pragma warning disable CS8625
            var commentReplyPost = new TraktCommentUpdatePost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => commentReplyPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            commentReplyPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            commentReplyPost.Comment = "one two three four five";
            act.ShouldNotThrow();

            // valid with GIF and null comment
            commentReplyPost.Comment = null;
            commentReplyPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            commentReplyPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktCommentUpdatePostSerialization()
        {
            var commentPost = new TraktCommentUpdatePost
            {
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\commentupdatepost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktCommentUpdatePostSerializationOmitsNullValues()
        {
            var commentPost = new TraktCommentUpdatePost
            {
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\commentupdatepost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
