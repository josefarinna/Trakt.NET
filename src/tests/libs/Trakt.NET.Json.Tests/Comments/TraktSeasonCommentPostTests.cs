namespace TraktNET.Json.Comments
{
    public sealed class TraktSeasonCommentPostTests
    {
        [Fact]
        public void TestTraktSeasonCommentPostValidate()
        {
#pragma warning disable CS8625
            var SeasonCommentPost = new TraktSeasonCommentPost
            {
                Comment = null
            };
#pragma warning restore CS8625

            // Comment = null
            Action act = () => SeasonCommentPost.Validate();
            act.ShouldThrow<TraktPostValidationException>();

            // Comment = less than five words
            SeasonCommentPost.Comment = "one two three four";
            act.ShouldThrow<TraktPostValidationException>();

            // Season = null
            SeasonCommentPost.Comment = "one two three four five";
            act.ShouldThrow<TraktPostValidationException>();

            // Season Ids = null
            SeasonCommentPost.Season = new TraktSeason();
            act.ShouldThrow<TraktPostValidationException>();

            // Season IDs have no valid id
            SeasonCommentPost.Season = new TraktSeason
            {
                IDs = new TraktSeasonIDs()
            };
            act.ShouldThrow<TraktPostValidationException>();

            // valid
            SeasonCommentPost.Season = new TraktSeason
            {
                IDs = new TraktSeasonIDs { Trakt = 1U }
            };
            act.ShouldNotThrow();

            // valid with GIF and null comment
            SeasonCommentPost.Comment = null;
            SeasonCommentPost.Gif = new TraktCommentGif
            {
                Url = "https://example.com/test.gif",
                Slug = "test-gif"
            };
            act.ShouldNotThrow();

            // valid with GIF and short comment
            SeasonCommentPost.Comment = "nice";
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktSeasonCommentPostSerialization()
        {
            var commentPost = new TraktSeasonCommentPost
            {
                Season = new TraktSeason { IDs = new TraktSeasonIDs { Trakt = 73640U } },
                Comment = "one two three four five comment",
                Spoiler = true,
                Gif = new TraktCommentGif { Url = "https://static.klipy.com/test.gif", Slug = "test-gif" },
                Sharing = new TraktConnections { Facebook = true, Twitter = false, Mastodon = true, Google = false, Tumblr = true, Medium = false, Slack = true, Apple = false, Dropbox = true, Microsoft = false }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\seasoncommentpost_request.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktSeasonCommentPostSerializationOmitsNullValues()
        {
            var commentPost = new TraktSeasonCommentPost
            {
                Season = new TraktSeason { IDs = new TraktSeasonIDs { Trakt = 73640U } },
                Comment = "one two three four five comment"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Comments\\seasoncommentpost_request_minimal.json");
            TestUtility.SerializeObject(commentPost).ShouldBe(expectedJson);
        }
    }
}
