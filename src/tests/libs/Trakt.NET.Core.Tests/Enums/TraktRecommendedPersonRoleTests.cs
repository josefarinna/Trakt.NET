using System.Text.Json;

namespace TraktNET.Enums
{
    public sealed class TraktRecommendedPersonRoleTests
    {
        [Fact]
        public void TestTraktRecommendedPersonRoleToJson()
        {
            TraktRecommendedPersonRole.Unspecified.ToJson().ShouldBeNull();
            TraktRecommendedPersonRole.Acting.ToJson().ShouldBe("acting");
            TraktRecommendedPersonRole.Directing.ToJson().ShouldBe("directing");
            TraktRecommendedPersonRole.Making.ToJson().ShouldBe("making");
            ((TraktRecommendedPersonRole)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestTraktRecommendedPersonRoleFromJson()
        {
            "unspecified".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Unspecified);
            "acting".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Acting);
            "directing".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Directing);
            "making".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Making);

            string? nullValue = null;
            nullValue.ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Unspecified);
            "invalid".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Unspecified);
            "".ToTraktRecommendedPersonRole().ShouldBe(TraktRecommendedPersonRole.Unspecified);
        }

        [Fact]
        public void TestTraktRecommendedPersonRoleDisplayName()
        {
            TraktRecommendedPersonRole.Unspecified.DisplayName().ShouldBe("Unspecified");
            TraktRecommendedPersonRole.Acting.DisplayName().ShouldBe("Acting");
            TraktRecommendedPersonRole.Directing.DisplayName().ShouldBe("Directing");
            TraktRecommendedPersonRole.Making.DisplayName().ShouldBe("Making");
            ((TraktRecommendedPersonRole)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestTraktRecommendedPersonRoleJsonConverter()
        {
            var converter = new TraktRecommendedPersonRoleJsonConverter();
            converter.CanConvert(typeof(TraktRecommendedPersonRole)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(TraktRecommendedPersonRole.Making, options).ShouldBe("\"making\"");
            JsonSerializer.Deserialize<TraktRecommendedPersonRole>("\"making\"", options).ShouldBe(TraktRecommendedPersonRole.Making);
            JsonSerializer.Deserialize<TraktRecommendedPersonRole>("\"acting\"", options).ShouldBe(TraktRecommendedPersonRole.Acting);
            JsonSerializer.Deserialize<TraktRecommendedPersonRole>("\"\"", options).ShouldBe(TraktRecommendedPersonRole.Unspecified);
        }
    }
}

