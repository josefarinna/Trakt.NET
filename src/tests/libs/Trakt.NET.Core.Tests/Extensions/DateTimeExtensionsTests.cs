namespace TraktNET.Extensions
{
    public sealed class DateTimeExtensionsTests
    {
        private static readonly DateTime s_utcDateTime = new(2026, 1, 1, 0, 30, 45, 123, DateTimeKind.Utc);

        [Fact]
        public void TestToTraktUniversalTimeKeepsUTC()
        {
            DateTime value = s_utcDateTime.ToTraktUniversalTime();

            value.ShouldBe(s_utcDateTime);
            value.Kind.ShouldBe(DateTimeKind.Utc);
        }

        [Fact]
        public void TestToTraktUniversalTimeConvertsLocal()
        {
            DateTime value = s_utcDateTime.ToLocalTime().ToTraktUniversalTime();

            value.ShouldBe(s_utcDateTime);
            value.Kind.ShouldBe(DateTimeKind.Utc);
        }

        // A time without a kind is read as UTC: converting it would shift it by the time zone of the machine.
        [Fact]
        public void TestToTraktUniversalTimeReadsUnspecifiedAsUTC()
        {
            DateTime value = DateTime.SpecifyKind(s_utcDateTime, DateTimeKind.Unspecified).ToTraktUniversalTime();

            value.ShouldBe(s_utcDateTime);
            value.Kind.ShouldBe(DateTimeKind.Utc);
        }

        [Theory]
        [InlineData(DateTimeKind.Utc)]
        [InlineData(DateTimeKind.Unspecified)]
        public void TestToTraktSortDateTimeString(DateTimeKind kind)
            => DateTime.SpecifyKind(s_utcDateTime, kind).ToTraktSortDateTimeString().ShouldBe("2026-01-01");

        // A date at midnight without a kind keeps its day, whatever the time zone of the machine.
        [Fact]
        public void TestToTraktSortDateTimeStringKeepsDateWithoutKind()
            => new DateTime(2026, 3, 15).ToTraktSortDateTimeString().ShouldBe("2026-03-15");

        [Theory]
        [InlineData(DateTimeKind.Utc)]
        [InlineData(DateTimeKind.Unspecified)]
        public void TestToTraktLongDateTimeString(DateTimeKind kind)
            => DateTime.SpecifyKind(s_utcDateTime, kind).ToTraktLongDateTimeString().ShouldBe("2026-01-01T00:30:45.123Z");

        [Fact]
        public void TestToTraktLongDateTimeStringConvertsLocal()
            => s_utcDateTime.ToLocalTime().ToTraktLongDateTimeString().ShouldBe("2026-01-01T00:30:45.123Z");

        [Theory]
        [InlineData(DateTimeKind.Utc)]
        [InlineData(DateTimeKind.Unspecified)]
        public void TestToTraktCacheEfficientLongDateTimeString(DateTimeKind kind)
            => DateTime.SpecifyKind(s_utcDateTime, kind).ToTraktCacheEfficientLongDateTimeString().ShouldBe("2026-01-01T00:00:00Z");

        [Theory]
        [InlineData("1956-03-07", "2016-03-07", 60)]
        [InlineData("1956-03-07", "2016-03-06", 59)]
        [InlineData("1956-03-07", "1956-03-07", 0)]
        [InlineData("1956-03-07", "1946-03-07", 0)]
        [InlineData("2000-02-29", "2001-02-27", 0)]
        [InlineData("2000-02-29", "2001-02-28", 1)]
        public void TestYearsBetween(string value, string otherDate, int expectedYears)
        {
#if NET7_0_OR_GREATER
            DateOnly? date = TestUtility.ParseDate(value);
            DateOnly? other = TestUtility.ParseDate(otherDate);
#else
            DateTime? date = DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
            DateTime? other = DateTime.Parse(otherDate, System.Globalization.CultureInfo.InvariantCulture);
#endif
            date.YearsBetween(other).ShouldBe(expectedYears);
        }
    }
}
