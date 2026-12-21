namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>
        /// Reports a <see cref="TraktPerson" /> for moderator review with the specified Trakt-ID or -Slug.
        /// </summary>
        /// <param name="traktPersonIDOrSlug">The person's Trakt-ID or -Slug.</param>
        /// <param name="reason">The reason for reporting the person. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postpeoplereport">
        /// Trakt API Documentation: People: Report a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        public Task<TraktResponse> ReportPersonAsync(string traktPersonIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
            => ReportPersonImplAsync(traktPersonIDOrSlug, reason, message, cancellationToken);

        /// <summary>
        /// Reports a <see cref="TraktPerson" /> for moderator review with the specified Trakt-ID.
        /// </summary>
        /// <param name="traktPersonID">The person's Trakt-ID.</param>
        /// <param name="reason">The reason for reporting the person. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postpeoplereport">
        /// Trakt API Documentation: People: Report a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktPersonID"/> is 0.</exception>
        public Task<TraktResponse> ReportPersonAsync(uint traktPersonID, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("traktPersonID must not be 0", nameof(traktPersonID));

            return ReportPersonAsync(traktPersonID.ToInvariantCultureString(), reason, message, cancellationToken);
        }

        /// <summary>
        /// Reports a <see cref="TraktPerson" /> for moderator review with the specified <see cref="TraktPersonIDs" />.
        /// </summary>
        /// <param name="personIDs">The person's id's. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="reason">The reason for reporting the person. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postpeoplereport">
        /// Trakt API Documentation: People: Report a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        /// <exception cref="ArgumentException">Throw if the given <paramref name="personIDs" /> has not set any IDs.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="personIDs" /> is null.</exception>
        public Task<TraktResponse> ReportPersonAsync(TraktPersonIDs personIDs, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any IDs set", nameof(personIDs));

            return ReportPersonAsync(personIDs.BestID, reason, message, cancellationToken);
        }
    }
}
