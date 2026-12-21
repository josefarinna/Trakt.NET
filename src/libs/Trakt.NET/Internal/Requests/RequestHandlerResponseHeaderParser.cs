using System.Globalization;
using System.Net.Http.Headers;

namespace TraktNET
{
    internal static partial class RequestHandler
    {
        private static async Task<TraktResponseHeaders> ParseTraktResponseHeadersAsync(HttpResponseHeaders responseHeaders,
            CancellationToken cancellationToken = default)
        {
            var headers = new TraktResponseHeaders
            {
                Page = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_KEY),
                Limit = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_LIMIT_KEY),
                PageCount = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_PAGE_COUNT_KEY),
                ItemCount = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PAGINATION_ITEM_COUNT_KEY),
                TrendingUserCount = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_TRENDING_USER_COUNT_KEY),
                SortBy = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_SORT_BY_KEY)?.ToTraktSortBy(),
                AppliedSortBy = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_APPLIED_SORT_BY)?.ToTraktSortBy(),
                SortHow = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_SORT_HOW_KEY)?.ToTraktSortHow(),
                AppliedSortHow = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_APPLIED_SORT_HOW)?.ToTraktSortHow(),
                StartDate = GetUtcDateTimeHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_STARTDATE_KEY),
                EndDate = GetUtcDateTimeHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ENDDATE_KEY),
                IsPrivateUser = GetBoolHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_PRIVATE_USER_KEY),
                ItemID = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ITEM_ID),
                ItemType = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ITEM_TYPE),
                RateLimit = await GetRateLimitHeaderValueAsync(responseHeaders, cancellationToken).ConfigureAwait(false),
                RetryAfter = GetRetryAfterSeconds(responseHeaders),
                UpgradeURL = GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_UPGRADE_URL),
                IsVIPUser = GetBoolHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_VIP_USER),
                AccountLimit = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ACCOUNT_LIMIT),
                IsAccountLocked = GetBoolHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ACCOUNT_LOCKED),
                IsAccountDeactivated = GetBoolHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_ACCOUNT_DEACTIVATED),
                ListTotalRuntime = GetUIntHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_LIST_TOTAL_RUNTIME)
            };

            return headers;
        }

        private static string? GetHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => responseHeaders.TryGetValues(headerName, out IEnumerable<string>? values) ? values.FirstOrDefault() : null;

        private static uint? GetUIntHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => uint.TryParse(GetHeaderValue(responseHeaders, headerName), NumberStyles.None, CultureInfo.InvariantCulture, out uint value) ? value : null;

        private static bool? GetBoolHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => bool.TryParse(GetHeaderValue(responseHeaders, headerName), out bool value) ? value : null;

        /// <summary>
        /// Gets the UTC date of a header: a date with an offset is converted to UTC, and one without an offset is already UTC, as
        /// every date of the Trakt API, instead of a date of the time zone of the machine.
        /// </summary>
        private static DateTime? GetUtcDateTimeHeaderValue(HttpResponseHeaders responseHeaders, string headerName)
            => DateTime.TryParse(GetHeaderValue(responseHeaders, headerName), CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out DateTime value)
                ? value
                : null;

        /// <summary>
        /// Gets the seconds to wait of the <c>Retry-After</c> header, which is a number of seconds or an HTTP date (the time to wait
        /// until, rounded up to seconds; a date in the past is no time to wait, and one beyond the range of the seconds is the
        /// longest wait).
        /// </summary>
        private static uint? GetRetryAfterSeconds(HttpResponseHeaders responseHeaders)
        {
            TimeSpan? delay = responseHeaders.RetryAfter switch
            {
                { Delta: TimeSpan delta } => delta,
                { Date: DateTimeOffset date } => date - DateTimeOffset.UtcNow,
                _ => null
            };

            return delay is TimeSpan value ? (uint)Math.Min(uint.MaxValue, Math.Ceiling(Math.Max(0, value.TotalSeconds))) : null;
        }

        private static Task<TraktRateLimitInfo?> GetRateLimitHeaderValueAsync(HttpResponseHeaders responseHeaders, CancellationToken cancellationToken)
            => TryReadJsonAsync<TraktRateLimitInfo>(GetHeaderValue(responseHeaders, Constants.ResponseHeaders.HEADER_RATE_LIMIT), cancellationToken);
    }
}
