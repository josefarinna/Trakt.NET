namespace TraktNET
{
    public sealed partial class TraktListsModule
    {
        /// <summary>Reports a list for moderator review with the specified Trakt-ID or -Slug.</summary>
        /// <param name="listIDOrSlug">The id or slug of the list, which should be reported. See also <seealso cref="TraktListIDs" />.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postlistsreport">
        /// Trakt API Documentation: Lists: Report a list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> ReportListAsync(string listIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
            => ReportListImplAsync(listIDOrSlug, reason, message, cancellationToken);

        /// <summary>Reports a list for moderator review with the specified Trakt ID.</summary>
        /// <param name="traktListID">The Trakt ID of the list, which should be reported. See also <seealso cref="TraktListIDs" />.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postlistsreport">
        /// Trakt API Documentation: Lists: Report a list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> ReportListAsync(uint traktListID, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return ReportListAsync(traktListID.ToInvariantCultureString(), reason, message, cancellationToken);
        }

        /// <summary>Reports a list for moderator review with the specified <see cref="TraktListIDs" />.</summary>
        /// <param name="listIDs">The ids of the list, which should be reported. See also <seealso cref="TraktListIDs" />.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postlistsreport">
        /// Trakt API Documentation: Lists: Report a list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> ReportListAsync(TraktListIDs listIDs, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return ReportListAsync(listIDs.BestID, reason, message, cancellationToken);
        }

        /// <summary>Reports a list for moderator review with the specified <see cref="TraktList" />.</summary>
        /// <param name="list">The list, which should be reported. See also <seealso cref="TraktList" />.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postlistsreport">
        /// Trakt API Documentation: Lists: Report a list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> ReportListAsync(TraktList list, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return ReportListAsync(list.IDs!, reason, message, cancellationToken);
        }
    }
}
