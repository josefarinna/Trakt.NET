namespace TraktNET.Json.Comments
{
    public sealed class TraktEpisodeCommentPostTests
    {
        [Fact]
        public void TestTraktEpisodeCommentPostValidate()
        {
#pragma warning disable CS8625
            var episodeCommentPost = new TraktEpisodeCommentPost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => episodeCommentPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            episodeCommentPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // Episode = null
            episodeCommentPost.Comment = "one two three four five";
            act.ShouldThrow<TraktPostValidationException>();

            // Episode Ids = null
            episodeCommentPost.Episode = new TraktEpisode();
            act.ShouldThrow<TraktPostValidationException>();

            // Episode IDs have no valid id
            episodeCommentPost.Episode = new TraktEpisode
            {
                IDs = new TraktEpisodeIDs()
            };
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            episodeCommentPost.Episode = new TraktEpisode
            {
                IDs = new TraktEpisodeIDs { Trakt = 1U }
            };
            act.ShouldNotThrow();

            // valid with GIF and null comment
            episodeCommentPost.Comment = null;
            episodeCommentPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            episodeCommentPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktEpisodeCommentPostSerialization()
        {
            var commentPost = new TraktEpisodeCommentPost
            {
                Episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 73640U } },
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" },
                Sharing = new TraktConnections { Facebook = true, Twitter = false, Mastodon = true, Google = false, Tumblr = true, Medium = false, Slack = true, Apple = false, Dropbox = true, Microsoft = false }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\episodecommentpost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktEpisodeCommentPostSerializationOmitsNullValues()
        {
            var commentPost = new TraktEpisodeCommentPost
            {
                Episode = new TraktEpisode { IDs = new TraktEpisodeIDs { Trakt = 73640U } },
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\episodecommentpost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
