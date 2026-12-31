namespace TraktNET
{
    public sealed partial class TraktRecommendationsModule
    {
        /// <summary>Hides a person with the given Trakt-ID or -Slug from getting recommended anymore.</summary>
        /// <param name="personIDOrSlug">The Trakt-ID or -Slug of the person to hide from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para><see href="https://developer.trakt.tv/reference/postrecommendationspeoplehide">
        /// Trakt API Documentation: Recommendations: Hide a recommended person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        public Task<TraktResponse> HidePersonRecommendationAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
            => HidePersonRecommendationImplAsync(personIDOrSlug, cancellationToken);

        /// <summary>Hides a person with the given Trakt-ID from getting recommended anymore.</summary>
        /// <param name="traktPersonID">The Trakt-ID of the person to hide from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para><see href="https://developer.trakt.tv/reference/postrecommendationspeoplehide">
        /// Trakt API Documentation: Recommendations: Hide a recommended person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="traktPersonID" /> is 0.</exception>
        public Task<TraktResponse> HidePersonRecommendationAsync(uint traktPersonID, CancellationToken cancellationToken = default)
        {
            if (traktPersonID == 0)
                throw new ArgumentException("person id must not be 0", nameof(traktPersonID));

            return HidePersonRecommendationAsync(traktPersonID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Hides a person with the given <see cref="TraktPersonIDs" /> from getting recommended anymore.</summary>
        /// <param name="personIDs">The IDs of the person to hide from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para><see href="https://developer.trakt.tv/reference/postrecommendationspeoplehide">
        /// Trakt API Documentation: Recommendations: Hide a recommended person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="personIDs" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="personIDs" /> has not any IDs set.</exception>
        public Task<TraktResponse> HidePersonRecommendationAsync(TraktPersonIDs personIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(personIDs);

            if (string.IsNullOrEmpty(personIDs.BestID))
                throw new ArgumentException($"{nameof(personIDs)} has not any IDs set", nameof(personIDs));

            return HidePersonRecommendationAsync(personIDs.BestID, cancellationToken);
        }

        /// <summary>Hides the given person from getting recommended anymore.</summary>
        /// <param name="person">The person to hide from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required. VIP only.
        /// <para><see href="https://developer.trakt.tv/reference/postrecommendationspeoplehide">
        /// Trakt API Documentation: Recommendations: Hide a recommended person
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="person" /> or its IDs are null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="person" /> has not any IDs set.</exception>
        public Task<TraktResponse> HidePersonRecommendationAsync(TraktPersonMinimal person, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(person);

            return HidePersonRecommendationAsync(person.IDs!, cancellationToken);
        }
    }
}

