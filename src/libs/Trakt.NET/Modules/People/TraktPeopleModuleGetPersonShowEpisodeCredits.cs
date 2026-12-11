namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>
        /// Gets the episodes of a show where a person with the given Trakt-ID or -Slug is credited in the cast or crew,
        /// sorted by season and episode number (specials are not included).
        /// </summary>
        /// <param name="personIDOrSlug">The Trakt-ID or -Slug of the person.</param>
        /// <param name="showIDOrSlug">The Trakt-ID or -Slug of the show.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the episodes.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="page">Specifies the page which should be queried. Defaults to the first page.</param>
        /// <param name="limit">Specifies the maximum count of items which should be returned per page.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A paged list response of type <see cref="TraktPagedResponse{TResponseContentType}" /> containing the queried episode credits.
        /// <para>See also <seealso cref="TraktPagedResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowEpisodeCredit" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://developer.trakt.tv/reference/getpeopleshowepisodes">
        /// Trakt API Documentation: People: Show Episode Credits
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>> GetPersonShowEpisodeCreditsAsync(
            string personIDOrSlug, string showIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
            => GetPersonShowEpisodeCreditsImplAsync(personIDOrSlug, showIDOrSlug, extendedInfo, page, limit, cancellationToken);

        /// <summary>
        /// Gets the episodes of a show where a person with the given Trakt-ID is credited in the cast or crew,
        /// sorted by season and episode number (specials are not included).
        /// </summary>
        /// <param name="traktPersonID">The person's Trakt-ID. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="traktShowID">The show's Trakt-ID. See also <seealso cref="TraktShowIDs" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the episodes.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="page">Specifies the page which should be queried. Defaults to the first page.</param>
        /// <param name="limit">Specifies the maximum count of items which should be returned per page.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A paged list response of type <see cref="TraktPagedResponse{TResponseContentType}" /> containing the queried episode credits.
        /// <para>See also <seealso cref="TraktPagedResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowEpisodeCredit" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://developer.trakt.tv/reference/getpeopleshowepisodes">
        /// Trakt API Documentation: People: Show Episode Credits
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="traktPersonID" /> or <paramref name="traktShowID" /> is 0.</exception>
        public Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>> GetPersonShowEpisodeCreditsAsync(
            uint traktPersonID, uint traktShowID, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            if (traktShowID == 0)
                throw new ArgumentException("show id must not be 0", nameof(traktShowID));

            return GetPersonShowEpisodeCreditsAsync(
                traktPersonID.ToInvariantCultureString(), traktShowID.ToInvariantCultureString(),
                extendedInfo, page, limit, cancellationToken);
        }

        /// <summary>
        /// Gets the episodes of a show where a person is credited in the cast or crew,
        /// sorted by season and episode number (specials are not included).
        /// </summary>
        /// <param name="personIDs">The person's IDs. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="showIDs">The show's IDs. See also <seealso cref="TraktShowIDs" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the episodes.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="page">Specifies the page which should be queried. Defaults to the first page.</param>
        /// <param name="limit">Specifies the maximum count of items which should be returned per page.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A paged list response of type <see cref="TraktPagedResponse{TResponseContentType}" /> containing the queried episode credits.
        /// <para>See also <seealso cref="TraktPagedResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowEpisodeCredit" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://developer.trakt.tv/reference/getpeopleshowepisodes">
        /// Trakt API Documentation: People: Show Episode Credits
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="personIDs" /> or <paramref name="showIDs" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if <paramref name="personIDs" /> or <paramref name="showIDs" /> has no valid IDs set.</exception>
        public Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>> GetPersonShowEpisodeCreditsAsync(
            TraktPersonIDs personIDs, TraktShowIDs showIDs, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);
            ArgumentValidator.ThrowIfNull(showIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any ids set", nameof(personIDs));

            if (string.IsNullOrEmpty(showIDs.BestID))
                throw new ArgumentException($"{nameof(showIDs)} has not any ids set", nameof(showIDs));

            return GetPersonShowEpisodeCreditsAsync(personIDs.BestID, showIDs.BestID, extendedInfo, page, limit, cancellationToken);
        }

        /// <summary>
        /// Gets the episodes of a show where a person is credited in the cast or crew,
        /// sorted by season and episode number (specials are not included).
        /// </summary>
        /// <param name="person">The person. See also <seealso cref="TraktPerson" />.</param>
        /// <param name="show">The show. See also <seealso cref="TraktShow" />.</param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the episodes.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="page">Specifies the page which should be queried. Defaults to the first page.</param>
        /// <param name="limit">Specifies the maximum count of items which should be returned per page.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A paged list response of type <see cref="TraktPagedResponse{TResponseContentType}" /> containing the queried episode credits.
        /// <para>See also <seealso cref="TraktPagedResponse{TResponseContentType}" /> and <seealso cref="TraktPersonShowEpisodeCredit" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://developer.trakt.tv/reference/getpeopleshowepisodes">
        /// Trakt API Documentation: People: Show Episode Credits
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="person" /> or <paramref name="show" /> is null.</exception>
        public Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>> GetPersonShowEpisodeCreditsAsync(
            TraktPerson person, TraktShow show, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(person);
            ArgumentValidator.ThrowIfNull(show);

            return GetPersonShowEpisodeCreditsAsync(person.IDs!, show.IDs!, extendedInfo, page, limit, cancellationToken);
        }
    }
}
