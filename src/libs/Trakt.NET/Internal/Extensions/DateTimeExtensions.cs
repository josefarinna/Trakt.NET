using System.Globalization;

namespace TraktNET
{
    internal static class DateTimeExtensions
    {
        private const string TraktLongDateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
        private const string TraktSortDateTimeFormat = "yyyy-MM-dd";

        /// <summary>
        /// Gets the value in UTC. A local time is converted, and a time without a kind (<see cref="DateTimeKind.Unspecified" />) is
        /// read as UTC, like the dates of the library and those, which the serializer writes without an offset: converting it
        /// would shift it by the time zone of the machine (e.g. a date at midnight to the previous day).
        /// </summary>
        internal static DateTime ToTraktUniversalTime(this DateTime value)
            => value.Kind switch
            {
                DateTimeKind.Local => value.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
                _ => value
            };

        internal static string ToTraktSortDateTimeString(this DateTime value)
            => value.ToTraktUniversalTime().ToString(TraktSortDateTimeFormat, CultureInfo.InvariantCulture);

        internal static string ToTraktLongDateTimeString(this DateTime value)
            => value.ToTraktUniversalTime().ToString(TraktLongDateTimeFormat, CultureInfo.InvariantCulture);

        internal static string ToTraktCacheEfficientLongDateTimeString(this DateTime value)
        {
            DateTime dateTime = value.ToTraktUniversalTime();
            return $"{dateTime.Year}-{dateTime.Month:00}-{dateTime.Day:00}T{dateTime.Hour:00}:00:00Z";
        }

        // The completed years from value to otherDate, or zero, if otherDate is before value (e.g. a death before the birthday).
#if NET7_0_OR_GREATER
        internal static int YearsBetween(this DateOnly? value, DateOnly? otherDate)
            => value.GetValueOrDefault().YearsBetween(otherDate.GetValueOrDefault());

        internal static int YearsBetween(this DateOnly value, DateOnly otherDate)
        {
            if (otherDate <= value)
                return 0;

            int years = otherDate.Year - value.Year;

            if (otherDate < value.AddYears(years))
                years--;

            return years;
        }
#else
        internal static int YearsBetween(this DateTime? value, DateTime? otherDate)
            => value.GetValueOrDefault().YearsBetween(otherDate.GetValueOrDefault());

        internal static int YearsBetween(this DateTime value, DateTime otherDate)
        {
            DateTime date = value.Date;
            DateTime other = otherDate.Date;

            if (other <= date)
                return 0;

            int years = other.Year - date.Year;

            if (other < date.AddYears(years))
                years--;

            return years;
        }
#endif
    }
}
