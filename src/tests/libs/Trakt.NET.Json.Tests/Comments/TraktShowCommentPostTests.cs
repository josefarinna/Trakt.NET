namespace TraktNET.Json.Comments
{
    public sealed class TraktShowCommentPostTests
    {
        [Fact]
        public void TestTraktShowCommentPostValidate()
        {
#pragma warning disable CS8625
            var ShowCommentPost = new TraktShowCommentPost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => ShowCommentPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            ShowCommentPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // Show = null
            ShowCommentPost.Comment = "one two three four five";
            act.ShouldThrow<TraktPostValidationException>();

            // Show Ids = null
            ShowCommentPost.Show = new TraktShow();
            act.ShouldThrow<TraktPostValidationException>();

            // Show IDs have no valid id
            ShowCommentPost.Show = new TraktShow
            {
                IDs = new TraktShowIDs()
            };
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            ShowCommentPost.Show = new TraktShow
            {
                IDs = new TraktShowIDs { Trakt = 1U }
            };
            act.ShouldNotThrow();

            // valid with GIF and null comment
            ShowCommentPost.Comment = null;
            ShowCommentPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            ShowCommentPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktShowCommentPostSerialization()
        {
            var commentPost = new TraktShowCommentPost
            {
                Show = new TraktShow { IDs = new TraktShowIDs { Trakt = 73640U } },
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" },
                Sharing = new TraktConnections { Facebook = true, Twitter = false, Mastodon = true, Google = false, Tumblr = true, Medium = false, Slack = true, Apple = false, Dropbox = true, Microsoft = false }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\showcommentpost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktShowCommentPostSerializationOmitsNullValues()
        {
            var commentPost = new TraktShowCommentPost
            {
                Show = new TraktShow { IDs = new TraktShowIDs { Trakt = 73640U } },
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\showcommentpost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
