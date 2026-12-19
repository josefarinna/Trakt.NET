using Shouldly;
using Xunit;

namespace TraktNET.Json.Younify
{
    public sealed class TraktYounifyRefreshPostTests
    {
        [Fact]
        public void TestTraktYounifyRefreshPostDefaultConstructor()
        {
            var post = new TraktYounifyRefreshPost();

            post.SkipSync.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktYounifyRefreshPostSerialization()
        {
            var post = new TraktYounifyRefreshPost
            {
                SkipSync = true
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Younify\\refreshpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
