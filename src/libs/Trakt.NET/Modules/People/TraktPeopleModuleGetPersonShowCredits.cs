namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>Gets all shows where a person with the given Trakt-Id or -Slug is in the cast or crew.</summary>
        /// <param name="personIDOrSlug">The Trakt-Id or -Slug of the person, for which the shows should be queried.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the shows.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's show credits.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowCredits" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getpeopleshows">
        /// Trakt API Documentation: People: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktPersonShowCredits>> GetPersonShowCreditsAsync(string personIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
            => GetPersonShowCreditsImplAsync(personIDOrSlug, extendedInfo, cancellationToken);

        /// <summary>Gets all shows where a person with the given Trakt-Id or -Slug is in the cast or crew.</summary>
        /// <param name="traktPersonID">The person's Trakt-Id. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the shows.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's show credits.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowCredits" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getpeopleshows">
        /// Trakt API Documentation: People: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktPersonID"/> is 0.</exception>
        public Task<TraktResponse<TraktPersonShowCredits>> GetPersonShowCreditsAsync(uint traktPersonID, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            return GetPersonShowCreditsAsync(traktPersonID.ToInvariantCultureString(), extendedInfo, cancellationToken);
        }

        /// <summary>Gets all shows where a person with the given Trakt-Id or -Slug is in the cast or crew.</summary>
        /// <param name="personIDs">The person's ids. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the shows.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's show credits.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowCredits" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getpeopleshows">
        /// Trakt API Documentation: People: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="personIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="personIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktPersonShowCredits>> GetPersonShowCreditsAsync(TraktPersonIDs personIDs, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any ids set", nameof(personIDs));

            return GetPersonShowCreditsAsync(personIDs.BestID, extendedInfo, cancellationToken);
        }

        /// <summary>Gets all shows where a person with the given Trakt-Id or -Slug is in the cast or crew.</summary>
        /// <param name="person">The person. See also <seealso cref="TraktPerson" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the shows.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's show credits.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowCredits" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getpeopleshows">
        /// Trakt API Documentation: People: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="person"/> is null.</exception>
        public Task<TraktResponse<TraktPersonShowCredits>> GetPersonShowCreditsAsync(TraktPerson person, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(person);

            return GetPersonShowCreditsAsync(person.IDs!, extendedInfo, cancellationToken);
        }
    }
}
