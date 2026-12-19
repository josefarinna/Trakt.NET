namespace TraktNET.Json.Comments
{
    public sealed class TraktListCommentPostTests
    {
        [Fact]
        public void TestTraktListCommentPostValidate()
        {
#pragma warning disable CS8625
            var ListCommentPost = new TraktListCommentPost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => ListCommentPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            ListCommentPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // List = null
            ListCommentPost.Comment = "one two three four five";
            act.ShouldThrow<TraktPostValidationException>();

            // List Ids = null
            ListCommentPost.List = new TraktList();
            act.ShouldThrow<TraktPostValidationException>();

            // List IDs have no valid id
            ListCommentPost.List = new TraktList
            {
                IDs = new TraktListIDs()
            };
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            ListCommentPost.List = new TraktList
            {
                IDs = new TraktListIDs { Trakt = 1U }
            };
            act.ShouldNotThrow();

            // valid with GIF and null comment
            ListCommentPost.Comment = null;
            ListCommentPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            ListCommentPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktListCommentPostSerialization()
        {
            var commentPost = new TraktListCommentPost
            {
                List = new TraktList { IDs = new TraktListIDs { Trakt = 73640U } },
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" },
                Sharing = new TraktConnections { Facebook = true, Twitter = false, Mastodon = true, Google = false, Tumblr = true, Medium = false, Slack = true, Apple = false, Dropbox = true, Microsoft = false }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\listcommentpost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktListCommentPostSerializationOmitsNullValues()
        {
            var commentPost = new TraktListCommentPost
            {
                List = new TraktList { IDs = new TraktListIDs { Trakt = 73640U } },
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\listcommentpost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
