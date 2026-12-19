namespace TraktNET.Json.Users
{
    public sealed class TraktUserPersonalListPostTests
    {
        [Fact]
        public async Task TestTraktUserPersonalListPostSerialization()
        {
            var post = new TraktUserPersonalListPost
            {
                Name = "Star Wars in machete order",
                Description = "Next time you want to introduce someone to Star Wars for the first time, watch the films with them in this order.",
                Privacy = TraktListPrivacy.Friends,
                DisplayNumbers = true,
                AllowComments = false,
                SortBy = TraktSortBy.Rank,
                SortHow = TraktSortHow.Ascending
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\personallistpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktUserPersonalListPostSerializationOmitsNullValues()
        {
            var post = new TraktUserPersonalListPost
            {
                Name = "Star Wars in machete order"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\personallistpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}