namespace TraktNET.Json.Comments
{
    public sealed class TraktMovieCommentPostTests
    {
        [Fact]
        public void TestTraktMovieCommentPostValidate()
        {
#pragma warning disable CS8625
            var MovieCommentPost = new TraktMovieCommentPost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => MovieCommentPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            MovieCommentPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // Movie = null
            MovieCommentPost.Comment = "one two three four five";
            act.ShouldThrow<TraktPostValidationException>();

            // Movie Ids = null
            MovieCommentPost.Movie = new TraktMovie();
            act.ShouldThrow<TraktPostValidationException>();

            // Movie IDs have no valid id
            MovieCommentPost.Movie = new TraktMovie
            {
                IDs = new TraktMovieIDs()
            };
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            MovieCommentPost.Movie = new TraktMovie
            {
                IDs = new TraktMovieIDs { Trakt = 1U }
            };
            act.ShouldNotThrow();

            // valid with GIF and null comment
            MovieCommentPost.Comment = null;
            MovieCommentPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            MovieCommentPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktMovieCommentPostSerialization()
        {
            var commentPost = new TraktMovieCommentPost
            {
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 73640U } },
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" },
                Sharing = new TraktConnections { Facebook = true, Twitter = false, Mastodon = true, Google = false, Tumblr = true, Medium = false, Slack = true, Apple = false, Dropbox = true, Microsoft = false }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\moviecommentpost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktMovieCommentPostSerializationOmitsNullValues()
        {
            var commentPost = new TraktMovieCommentPost
            {
                Movie = new TraktMovie { IDs = new TraktMovieIDs { Trakt = 73640U } },
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\moviecommentpost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
