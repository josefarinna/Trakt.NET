namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>Stops following a <see cref="TraktPerson" /> with the specified Trakt-ID or -Slug.</summary>
        /// <param name="personIDOrSlug">The person's Trakt-ID or -Slug.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. Also returns 204 if the user did not follow the person.
        /// <para><see href="https://developer.trakt.tv/reference/deletepeopleunfollow">
        /// Trakt API Documentation: People: Unfollow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        public Task<TraktResponse> UnfollowPersonAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
            => UnfollowPersonImplAsync(personIDOrSlug, cancellationToken);

        /// <summary>Stops following a <see cref="TraktPerson" /> with the specified Trakt-ID.</summary>
        /// <param name="traktPersonID">The person's Trakt-ID.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. Also returns 204 if the user did not follow the person.
        /// <para><see href="https://developer.trakt.tv/reference/deletepeopleunfollow">
        /// Trakt API Documentation: People: Unfollow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="traktPersonID" /> is 0.</exception>
        public Task<TraktResponse> UnfollowPersonAsync(uint traktPersonID, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            return UnfollowPersonImplAsync(traktPersonID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Stops following a <see cref="TraktPerson" /> with the specified <see cref="TraktPersonIDs" />.</summary>
        /// <param name="personIDs">The person's IDs. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. Also returns 204 if the user did not follow the person.
        /// <para><see href="https://developer.trakt.tv/reference/deletepeopleunfollow">
        /// Trakt API Documentation: People: Unfollow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="personIDs" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="personIDs" /> has not any IDs set.</exception>
        public Task<TraktResponse> UnfollowPersonAsync(TraktPersonIDs personIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any IDs set", nameof(personIDs));

            return UnfollowPersonImplAsync(personIDs.BestID, cancellationToken);
        }

        /// <summary>Stops following the specified <see cref="TraktPersonMinimal" />.</summary>
        /// <param name="person">The person to unfollow. See also <seealso cref="TraktPersonMinimal" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. Also returns 204 if the user did not follow the person.
        /// <para><see href="https://developer.trakt.tv/reference/deletepeopleunfollow">
        /// Trakt API Documentation: People: Unfollow a person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="person" /> or its IDs are null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="person" /> has not any IDs set.</exception>
        public Task<TraktResponse> UnfollowPersonAsync(TraktPersonMinimal person, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(person);

            return UnfollowPersonAsync(person.IDs!, cancellationToken);
        }
    }
}

