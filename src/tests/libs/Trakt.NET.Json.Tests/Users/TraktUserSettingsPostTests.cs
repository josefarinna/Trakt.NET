namespace TraktNET.Json.Users
{
    public sealed class TraktUserSettingsPostTests
    {
        [Fact]
        public void TestTraktUserSettingsPostConstructor()
        {
            var post = new TraktUserSettingsPost();

            post.User.ShouldBeNull();
            post.Browsing.ShouldBeNull();
        }

        [Fact]
        public void TestTraktUserSettingsBrowsingPostConstructor()
        {
            var browsing = new TraktUserSettingsBrowsingPost();

            browsing.ShowRatingPrompt.ShouldBeNull();
            browsing.WatchOnlyOnce.ShouldBeNull();
            browsing.Locale.ShouldBeNull();
            browsing.Watchnow.ShouldBeNull();
        }

        [Fact]
        public async Task TestTraktUserSettingsPostFromJson()
        {
            TraktUserSettingsPost? post = await TestUtility.DeserializeJsonAsync<TraktUserSettingsPost>("Users\\usersettingspost.json");

            post.ShouldNotBeNull();
            
            // User
            post.User.ShouldNotBeNull();
            post.User.Name.ShouldBe("Sean New Name");
            post.User.About.ShouldBe("New about section text");
            post.User.Location.ShouldBe("Paris, France");
            post.User.Private.ShouldBe(true);
            post.User.Dob.ShouldBe("1990-05-15");

            // Browsing
            post.Browsing.ShouldNotBeNull();
            post.Browsing.ShowRatingPrompt.ShouldBe(true);
            post.Browsing.WatchOnlyOnce.ShouldBe(true);
            post.Browsing.Locale.ShouldBe("fr-FR");
            post.Browsing.Watchnow.ShouldNotBeNull();
            post.Browsing.Watchnow.Country.ShouldBe("fr");
            post.Browsing.Watchnow.Favorites.ShouldNotBeNull();
            post.Browsing.Watchnow.Favorites.ShouldBe([ "netflix" ]);
            post.Browsing.Watchnow.OnlyFavorites.ShouldBe(true);
        }

        [Fact]
        public async Task TestTraktUserSettingsPostSerialization()
        {
            var post = new TraktUserSettingsPost
            {
                User = new TraktUserSettingsUserPost
                {
                    Name = "Sean New Name",
                    About = "New about section text",
                    Location = "Paris, France",
                    Private = true,
                    Dob = "1990-05-15"
                },
                Browsing = new TraktUserSettingsBrowsingPost
                {
                    ShowRatingPrompt = true,
                    WatchOnlyOnce = true,
                    Locale = "fr-FR",
                    Watchnow = new TraktUserWatchnowSettings
                    {
                        Country = "fr",
                        Favorites = ["netflix"],
                        OnlyFavorites = true
                    }
                }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\usersettingspost.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktUserSettingsPostSerializationOmitsNullValues()
        {
            var post = new TraktUserSettingsPost
            {
                Browsing = new TraktUserSettingsBrowsingPost { WatchOnlyOnce = true }
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Users\\usersettingspost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }
    }
}
