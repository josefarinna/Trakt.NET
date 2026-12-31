using System.Text.Json;

namespace TraktNET.Enums
{
    public sealed class TraktFollowedPersonRoleTests
    {
        [Fact]
        public void TestTraktFollowedPersonRoleToJson()
        {
            TraktFollowedPersonRole.Unspecified.ToJson().ShouldBeNull();
            TraktFollowedPersonRole.Acting.ToJson().ShouldBe("acting");
            TraktFollowedPersonRole.Directing.ToJson().ShouldBe("directing");
            TraktFollowedPersonRole.Writing.ToJson().ShouldBe("writing");
            TraktFollowedPersonRole.Creating.ToJson().ShouldBe("creating");
            ((TraktFollowedPersonRole)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestTraktFollowedPersonRoleFromJson()
        {
            "unspecified".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Unspecified);
            "acting".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Acting);
            "directing".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Directing);
            "writing".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Writing);
            "creating".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Creating);

            string? nullValue = null;
            nullValue.ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Unspecified);
            "invalid".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Unspecified);
            "".ToTraktFollowedPersonRole().ShouldBe(TraktFollowedPersonRole.Unspecified);
        }

        [Fact]
        public void TestTraktFollowedPersonRoleDisplayName()
        {
            TraktFollowedPersonRole.Unspecified.DisplayName().ShouldBe("Unspecified");
            TraktFollowedPersonRole.Acting.DisplayName().ShouldBe("Acting");
            TraktFollowedPersonRole.Directing.DisplayName().ShouldBe("Directing");
            TraktFollowedPersonRole.Writing.DisplayName().ShouldBe("Writing");
            TraktFollowedPersonRole.Creating.DisplayName().ShouldBe("Creating");
            ((TraktFollowedPersonRole)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestTraktFollowedPersonRoleJsonConverter()
        {
            var converter = new TraktFollowedPersonRoleJsonConverter();
            converter.CanConvert(typeof(TraktFollowedPersonRole)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = TestUtility.CreateConverterOptions(converter);

            JsonSerializer.Serialize(TraktFollowedPersonRole.Directing, options).ShouldBe("\"directing\"");
            JsonSerializer.Deserialize<TraktFollowedPersonRole>("\"directing\"", options).ShouldBe(TraktFollowedPersonRole.Directing);
            JsonSerializer.Deserialize<TraktFollowedPersonRole>("\"creating\"", options).ShouldBe(TraktFollowedPersonRole.Creating);
            JsonSerializer.Deserialize<TraktFollowedPersonRole>("\"\"", options).ShouldBe(TraktFollowedPersonRole.Unspecified);
        }
    }
}

