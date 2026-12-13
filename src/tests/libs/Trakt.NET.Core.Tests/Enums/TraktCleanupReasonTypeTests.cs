using System.Text.Json;

namespace TraktNET.Enums
{
    public sealed class TraktCleanupReasonTypeTests
    {
        [Fact]
        public void TestTraktCleanupReasonTypeToJson()
        {
            TraktCleanupReasonType.Unspecified.ToJson().ShouldBeNull();
            TraktCleanupReasonType.Age.ToJson().ShouldBe("age");
            TraktCleanupReasonType.Rating.ToJson().ShouldBe("rating");
            TraktCleanupReasonType.Ended.ToJson().ShouldBe("ended");
            TraktCleanupReasonType.Runtime.ToJson().ShouldBe("runtime");
            TraktCleanupReasonType.Taste.ToJson().ShouldBe("taste");
            ((TraktCleanupReasonType)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestTraktCleanupReasonTypeFromJson()
        {
            "unspecified".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Unspecified);
            "age".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Age);
            "rating".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Rating);
            "ended".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Ended);
            "runtime".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Runtime);
            "taste".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Taste);

            string? nullValue = null;
            nullValue.ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Unspecified);
            "invalid".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Unspecified);
            "".ToTraktCleanupReasonType().ShouldBe(TraktCleanupReasonType.Unspecified);
        }

        [Fact]
        public void TestTraktCleanupReasonTypeDisplayName()
        {
            TraktCleanupReasonType.Unspecified.DisplayName().ShouldBe("Unspecified");
            TraktCleanupReasonType.Age.DisplayName().ShouldBe("Age");
            TraktCleanupReasonType.Rating.DisplayName().ShouldBe("Rating");
            TraktCleanupReasonType.Ended.DisplayName().ShouldBe("Ended");
            TraktCleanupReasonType.Runtime.DisplayName().ShouldBe("Runtime");
            TraktCleanupReasonType.Taste.DisplayName().ShouldBe("Taste");
            ((TraktCleanupReasonType)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestTraktCleanupReasonTypeJsonConverter()
        {
            var converter = new TraktCleanupReasonTypeJsonConverter();
            converter.CanConvert(typeof(TraktCleanupReasonType)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(TraktCleanupReasonType.Age, options).ShouldBe("\"age\"");
            JsonSerializer.Deserialize<TraktCleanupReasonType>("\"age\"", options).ShouldBe(TraktCleanupReasonType.Age);
            JsonSerializer.Deserialize<TraktCleanupReasonType>("\"\"", options).ShouldBe(TraktCleanupReasonType.Unspecified);
        }
    }
}

