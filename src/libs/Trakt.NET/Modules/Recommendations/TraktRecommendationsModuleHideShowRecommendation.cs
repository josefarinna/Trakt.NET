namespace TraktNET
{
    public sealed partial class TraktRecommendationsModule
    {
        /// <summary>Hides a show with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="showIDOrSlug">The Trakt-Id or -Slug or an IMDB-Id of the show, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsshowshide">
        /// Trakt API Documentation: Recommendations: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> HideShowRecommendationAsync(string showIDOrSlug, CancellationToken cancellationToken = default)
            => HideShowRecommendationImplAsync(showIDOrSlug, cancellationToken);

        /// <summary>Hides a show with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="traktShowID">The Trakt-Id of the show, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsshowshide">
        /// Trakt API Documentation: Recommendations: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktShowID"/> is 0.</exception>
        public Task<TraktResponse> HideShowRecommendationAsync(uint traktShowID, CancellationToken cancellationToken = default)
        {
            if (traktShowID == 0)
                throw new ArgumentException("show id must not be 0", nameof(traktShowID));

            return HideShowRecommendationAsync(traktShowID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Hides a show with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="showIDs">The ids of the show, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsshowshide">
        /// Trakt API Documentation: Recommendations: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="showIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="showIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> HideShowRecommendationAsync(TraktShowIDs showIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(showIDs);

            if (string.IsNullOrEmpty(showIDs.BestID))
                throw new ArgumentException($"{nameof(showIDs)} has not any ids set", nameof(showIDs));

            return HideShowRecommendationAsync(showIDs.BestID, cancellationToken);
        }

        /// <summary>Hides a show with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="show">The show, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsshowshide">
        /// Trakt API Documentation: Recommendations: Shows
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="show"/> is null.</exception>
        public Task<TraktResponse> HideShowRecommendationAsync(TraktShow show, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(show);

            return HideShowRecommendationAsync(show.IDs!, cancellationToken);
        }
    }
}
