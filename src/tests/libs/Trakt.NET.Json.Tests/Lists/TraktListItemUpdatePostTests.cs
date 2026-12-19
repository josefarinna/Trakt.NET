namespace TraktNET.Json.Lists
{
    public sealed partial class TraktListItemUpdatePostTests
    {
        [Fact]
        public void TestListItemUpdatePostDefaultConstructor()
        {
            var listItemUpdatePost = new TraktListItemUpdatePost();
            listItemUpdatePost.Notes.ShouldBeNull();
        }

        [Fact]
        public async Task TestListItemUpdatePostFromJson()
        {
            TraktListItemUpdatePost? listItemUpdatePost = await TestUtility.DeserializeJsonAsync<TraktListItemUpdatePost>("Lists\\listitemupdate.json");

            listItemUpdatePost.ShouldNotBeNull();
            listItemUpdatePost.Notes.ShouldBe("This is a great movie!");
        }

        [Fact]
        public async Task TestListItemUpdatePostSerialization()
        {
            var listItemUpdatePost = new TraktListItemUpdatePost
            {
                Notes = "This is a great movie!"
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Lists\\listitemupdate.json");
            TestUtility.SerializeObject(listItemUpdatePost).ShouldBe(expectedJson);
        }

        [Fact]
        public void TestListItemUpdatePostSerializationKeepsNullNotes()
        {
            // A null value deletes the notes, so it must be sent.
            TestUtility.SerializeObject(new TraktListItemUpdatePost()).ShouldBe("""{"notes":null}""");
        }
    }
}
