namespace TraktNET
{
    public sealed partial class TraktRecommendationsModule
    {
        /// <summary>Hides a movie with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="movieIDOrSlug">The Trakt-Id or -Slug or an IMDB-Id of the movie, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsmovieshide">
        /// Trakt API Documentation: Recommendations: Movies
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> HideMovieRecommendationAsync(string movieIDOrSlug, CancellationToken cancellationToken = default)
            => HideMovieRecommendationImplAsync(movieIDOrSlug, cancellationToken);

        /// <summary>Hides a movie with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="traktMovieID">The Trakt-Id of the movie, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsmovieshide">
        /// Trakt API Documentation: Recommendations: Movies
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktMovieID"/> is 0.</exception>
        public Task<TraktResponse> HideMovieRecommendationAsync(uint traktMovieID, CancellationToken cancellationToken = default)
        {
            if (traktMovieID == 0)
                throw new ArgumentException("movie id must not be 0", nameof(traktMovieID));

            return HideMovieRecommendationAsync(traktMovieID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Hides a movie with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="movieIDs">The ids of the movie, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsmovieshide">
        /// Trakt API Documentation: Recommendations: Movies
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="movieIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="movieIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> HideMovieRecommendationAsync(TraktMovieIDs movieIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(movieIDs);

            if (string.IsNullOrEmpty(movieIDs.BestID))
                throw new ArgumentException($"{nameof(movieIDs)} has not any ids set", nameof(movieIDs));

            return HideMovieRecommendationAsync(movieIDs.BestID, cancellationToken);
        }

        /// <summary>Hides a movie with the given Trakt-Id or -Slug or IMDB-Id from getting recommended anymore.</summary>
        /// <param name="movie">The movie, which should be hidden from recommendations.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleterecommendationsmovieshide">
        /// Trakt API Documentation: Recommendations: Movies
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="movie"/> is null.</exception>
        public Task<TraktResponse> HideMovieRecommendationAsync(TraktMovie movie, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(movie);

            return HideMovieRecommendationAsync(movie.IDs!, cancellationToken);
        }
    }
}
