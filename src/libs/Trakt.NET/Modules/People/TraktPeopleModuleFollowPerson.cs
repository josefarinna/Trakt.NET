namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>Follows a <see cref="TraktPerson" /> with the specified Trakt-ID or -Slug.</summary>
        /// <param name="personIDOrSlug">The person's Trakt-ID or -Slug.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the followed person and follow timestamp.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktFollowedPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para>Returns 201 for a new follow and 200 with the original <see cref="TraktFollowedPerson.FollowedAt" /> if already following.</para>
        /// <para><see href="https://developer.trakt.tv/reference/postpeoplefollow">
        /// Trakt API Documentation: People: Follow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails (e.g. 404 not found, 409 not followable, 420 limit reached).</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        public Task<TraktResponse<TraktFollowedPerson>> FollowPersonAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
            => FollowPersonImplAsync(personIDOrSlug, cancellationToken);

        /// <summary>Follows a <see cref="TraktPerson" /> with the specified Trakt-ID.</summary>
        /// <param name="traktPersonID">The person's Trakt-ID.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the followed person and follow timestamp.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktFollowedPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para>Returns 201 for a new follow and 200 with the original <see cref="TraktFollowedPerson.FollowedAt" /> if already following.</para>
        /// <para><see href="https://developer.trakt.tv/reference/postpeoplefollow">
        /// Trakt API Documentation: People: Follow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails (e.g. 404 not found, 409 not followable, 420 limit reached).</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="traktPersonID" /> is 0.</exception>
        public Task<TraktResponse<TraktFollowedPerson>> FollowPersonAsync(uint traktPersonID, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            return FollowPersonImplAsync(traktPersonID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Follows a <see cref="TraktPerson" /> with the specified <see cref="TraktPersonIDs" />.</summary>
        /// <param name="personIDs">The person's IDs. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the followed person and follow timestamp.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktFollowedPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para>Returns 201 for a new follow and 200 with the original <see cref="TraktFollowedPerson.FollowedAt" /> if already following.</para>
        /// <para><see href="https://developer.trakt.tv/reference/postpeoplefollow">
        /// Trakt API Documentation: People: Follow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails (e.g. 404 not found, 409 not followable, 420 limit reached).</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="personIDs" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="personIDs" /> has not any IDs set.</exception>
        public Task<TraktResponse<TraktFollowedPerson>> FollowPersonAsync(TraktPersonIDs personIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any IDs set", nameof(personIDs));

            return FollowPersonImplAsync(personIDs.BestID, cancellationToken);
        }

        /// <summary>Follows the specified <see cref="TraktPersonMinimal" />.</summary>
        /// <param name="person">The person to follow. See also <seealso cref="TraktPersonMinimal" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the followed person and follow timestamp.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktFollowedPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para>Returns 201 for a new follow and 200 with the original <see cref="TraktFollowedPerson.FollowedAt" /> if already following.</para>
        /// <para><see href="https://developer.trakt.tv/reference/postpeoplefollow">
        /// Trakt API Documentation: People: Follow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails (e.g. 404 not found, 409 not followable, 420 limit reached).</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="person" /> or its IDs are null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="person" /> has not any IDs set.</exception>
        public Task<TraktResponse<TraktFollowedPerson>> FollowPersonAsync(TraktPersonMinimal person, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(person);

            return FollowPersonAsync(person.IDs!, cancellationToken);
        }
    }
}

