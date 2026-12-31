using System.Text.Json;

namespace TraktNET.Enums
{
    public sealed class TraktPersonTitleTypeTests
    {
        [Fact]
        public void TestTraktPersonTitleTypeToJson()
        {
            TraktPersonTitleType.Unspecified.ToJson().ShouldBeNull();
            TraktPersonTitleType.Movie.ToJson().ShouldBe("movie");
            TraktPersonTitleType.Show.ToJson().ShouldBe("show");
            ((TraktPersonTitleType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestTraktPersonTitleTypeFromJson()
        {
            "unspecified".ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Unspecified);
            "movie".ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Movie);
            "show".ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Show);

            string? nullValue = null;
            nullValue.ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Unspecified);
            "invalid".ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Unspecified);
            "".ToTraktPersonTitleType().ShouldBe(TraktPersonTitleType.Unspecified);
        }

        [Fact]
        public void TestTraktPersonTitleTypeDisplayName()
        {
            TraktPersonTitleType.Unspecified.DisplayName().ShouldBe("Unspecified");
            TraktPersonTitleType.Movie.DisplayName().ShouldBe("Movie");
            TraktPersonTitleType.Show.DisplayName().ShouldBe("Show");
            ((TraktPersonTitleType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestTraktPersonTitleTypeJsonConverter()
        {
            var converter = new TraktPersonTitleTypeJsonConverter();
            converter.CanConvert(typeof(TraktPersonTitleType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(TraktPersonTitleType.Movie, options).ShouldBe("\"movie\"");
            JsonSerializer.Deserialize<TraktPersonTitleType>("\"movie\"", options).ShouldBe(TraktPersonTitleType.Movie);
            JsonSerializer.Deserialize<TraktPersonTitleType>("\"show\"", options).ShouldBe(TraktPersonTitleType.Show);
            JsonSerializer.Deserialize<TraktPersonTitleType>("\"\"", options).ShouldBe(TraktPersonTitleType.Unspecified);
        }
    }
}

