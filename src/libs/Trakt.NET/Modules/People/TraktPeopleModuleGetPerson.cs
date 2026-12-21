namespace TraktNET
{
    public sealed partial class TraktPeopleModule
    {
        /// <summary>Gets a <see cref="TraktPerson" /> with the given Trakt-Id or -Slug.</summary>
        /// <param name="personIDOrSlug">The person's Trakt-Id or -Slug. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="language">
        /// An optional language code (e.g. "pt", "pt-br") to pick the Wikipedia page language.
        /// </param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the person.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's data.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>With extended <see cref="TraktExtendedInfo.Full" />, <see cref="TraktPerson.SocialIDs" /> includes Twitter, Facebook, Instagram, TikTok, YouTube, Wikidata and Wikipedia.</para>
        /// <para><see href="https://docs.trakt.tv/reference/getpeoplesummary">
        /// Trakt API Documentation: People: Summary
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktPerson>> GetPersonAsync(string personIDOrSlug, string? language = null,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
            => GetPersonImplAsync(personIDOrSlug, language, extendedInfo, cancellationToken);

        /// <summary>Gets a <see cref="TraktPerson" /> with the given Trakt-Id or -Slug.</summary>
        /// <param name="traktPersonID">The person's Trakt-Id. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="language">
        /// An optional language code (e.g. "pt", "pt-br") to pick the Wikipedia page language.
        /// </param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the person.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's data.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>With extended <see cref="TraktExtendedInfo.Full" />, <see cref="TraktPerson.SocialIDs" /> includes Twitter, Facebook, Instagram, TikTok, YouTube, Wikidata and Wikipedia.</para>
        /// <para><see href="https://docs.trakt.tv/reference/getpeoplesummary">
        /// Trakt API Documentation: People: Summary
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktPersonID"/> is 0.</exception>
        public Task<TraktResponse<TraktPerson>> GetPersonAsync(uint traktPersonID, string? language = null,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            return GetPersonImplAsync(traktPersonID.ToInvariantCultureString(), language, extendedInfo, cancellationToken);
        }

        /// <summary>Gets a <see cref="TraktPerson" /> with the given Trakt-Id or -Slug.</summary>
        /// <param name="personIDs">The person's ids. See also <seealso cref="TraktPersonIDs" />.</param>
        /// <param name="language">
        /// An optional language code (e.g. "pt", "pt-br") to pick the Wikipedia page language.
        /// </param>
        /// <param name="extendedInfo">
        /// Specifies how much data should be queried about the person.
        /// <para>See also <seealso cref="TraktExtendedInfo" />.</para>
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried person's data.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktPerson" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para>With extended <see cref="TraktExtendedInfo.Full" />, <see cref="TraktPerson.SocialIDs" /> includes Twitter, Facebook, Instagram, TikTok, YouTube, Wikidata and Wikipedia.</para>
        /// <para><see href="https://docs.trakt.tv/reference/getpeoplesummary">
        /// Trakt API Documentation: People: Summary
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="personIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="personIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktPerson>> GetPersonAsync(TraktPersonIDs personIDs, string? language = null,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any ids set", nameof(personIDs));

            return GetPersonImplAsync(personIDs.BestID, language, extendedInfo, cancellationToken);
        }
    }
}
