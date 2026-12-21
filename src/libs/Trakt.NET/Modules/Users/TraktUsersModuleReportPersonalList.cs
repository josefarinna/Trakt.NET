namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Reports an user's list for moderator review.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be reported.</param>
        /// <param name="listIDOrSlug">The id or slug of the list, which should be reported.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreport">
        /// Trakt API Documentation: Users: Report a user's list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> ReportPersonalListAsync(string usernameOrSlug, string listIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
            => ReportUserListImplAsync(usernameOrSlug, listIDOrSlug, reason, message, cancellationToken);

        /// <summary>Reports an user's list for moderator review.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be reported.</param>
        /// <param name="traktListID">The Trakt-ID of the list, which should be reported.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreport">
        /// Trakt API Documentation: Users: Report a user's list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> ReportPersonalListAsync(string usernameOrSlug, uint traktListID, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return ReportPersonalListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), reason, message, cancellationToken);
        }

        /// <summary>Reports an user's list for moderator review.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be reported.</param>
        /// <param name="listIDs">The ids of the list, which should be reported.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreport">
        /// Trakt API Documentation: Users: Report a user's list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> ReportPersonalListAsync(string usernameOrSlug, TraktListIDs listIDs, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return ReportPersonalListAsync(usernameOrSlug, listIDs.BestID, reason, message, cancellationToken);
        }

        /// <summary>Reports an user's list for moderator review.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be reported.</param>
        /// <param name="list">The list, which should be reported.</param>
        /// <param name="reason">The reason for reporting the list. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreport">
        /// Trakt API Documentation: Users: Report a user's list
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> ReportPersonalListAsync(string usernameOrSlug, TraktList list, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return ReportPersonalListAsync(usernameOrSlug, list.IDs!, reason, message, cancellationToken);
        }
    }
}
