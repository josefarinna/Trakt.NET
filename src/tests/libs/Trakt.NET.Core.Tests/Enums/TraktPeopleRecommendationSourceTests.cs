using System.Text.Json;

namespace TraktNET.Enums
{
    public sealed class TraktPeopleRecommendationSourceTests
    {
        [Fact]
        public void TestTraktPeopleRecommendationSourceToJson()
        {
            TraktPeopleRecommendationSource.Unspecified.ToJson().ShouldBeNull();
            TraktPeopleRecommendationSource.Taste.ToJson().ShouldBe("taste");
            TraktPeopleRecommendationSource.Popular.ToJson().ShouldBe("popular");
            ((TraktPeopleRecommendationSource)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestTraktPeopleRecommendationSourceFromJson()
        {
            "unspecified".ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Unspecified);
            "taste".ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Taste);
            "popular".ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Popular);

            string? nullValue = null;
            nullValue.ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Unspecified);
            "invalid".ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Unspecified);
            "".ToTraktPeopleRecommendationSource().ShouldBe(TraktPeopleRecommendationSource.Unspecified);
        }

        [Fact]
        public void TestTraktPeopleRecommendationSourceDisplayName()
        {
            TraktPeopleRecommendationSource.Unspecified.DisplayName().ShouldBe("Unspecified");
            TraktPeopleRecommendationSource.Taste.DisplayName().ShouldBe("Taste");
            TraktPeopleRecommendationSource.Popular.DisplayName().ShouldBe("Popular");
            ((TraktPeopleRecommendationSource)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestTraktPeopleRecommendationSourceJsonConverter()
        {
            var converter = new TraktPeopleRecommendationSourceJsonConverter();
            converter.CanConvert(typeof(TraktPeopleRecommendationSource)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(TraktPeopleRecommendationSource.Taste, options).ShouldBe("\"taste\"");
            JsonSerializer.Deserialize<TraktPeopleRecommendationSource>("\"taste\"", options).ShouldBe(TraktPeopleRecommendationSource.Taste);
            JsonSerializer.Deserialize<TraktPeopleRecommendationSource>("\"popular\"", options).ShouldBe(TraktPeopleRecommendationSource.Popular);
            JsonSerializer.Deserialize<TraktPeopleRecommendationSource>("\"\"", options).ShouldBe(TraktPeopleRecommendationSource.Unspecified);
        }
    }
}

