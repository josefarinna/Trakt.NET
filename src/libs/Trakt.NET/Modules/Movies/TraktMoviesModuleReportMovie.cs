namespace TraktNET
{
    public sealed partial class TraktMoviesModule
    {
        /// <summary>
        /// Reports a <see cref="TraktMovie" /> for moderator review with the specified Trakt-ID or -Slug.
        /// </summary>
        /// <param name="traktMovieIDOrSlug">The movie's Trakt-ID or -Slug.</param>
        /// <param name="reason">The reason for reporting the movie. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postmoviesreport">
        /// Trakt API Documentation: Movies: Report a movie
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        public Task<TraktResponse> ReportMovieAsync(string traktMovieIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
            => ReportMovieImplAsync(traktMovieIDOrSlug, reason, message, cancellationToken);

        /// <summary>
        /// Reports a <see cref="TraktMovie" /> for moderator review with the specified Trakt-ID.
        /// </summary>
        /// <param name="traktMovieID">The movie's Trakt-ID.</param>
        /// <param name="reason">The reason for reporting the movie. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postmoviesreport">
        /// Trakt API Documentation: Movies: Report a movie
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktMovieID"/> is 0.</exception>
        public Task<TraktResponse> ReportMovieAsync(uint traktMovieID, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            if (traktMovieID == 0)
                throw new ArgumentException("movie id must not be 0", nameof(traktMovieID));

            return ReportMovieAsync(traktMovieID.ToInvariantCultureString(), reason, message, cancellationToken);
        }

        /// <summary>
        /// Reports a <see cref="TraktMovie" /> for moderator review with the specified <see cref="TraktMovieIDs" />.
        /// </summary>
        /// <param name="movieIDs">The movie's IDs. See also <seealso cref="TraktMovieIDs" />.</param>
        /// <param name="reason">The reason for reporting the movie. See also <seealso cref="TraktReason" />.</param>
        /// <param name="message">An optional message providing additional context for the report.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postmoviesreport">
        /// Trakt API Documentation: Movies: Report a movie
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if the validation (e.g. invalid id) of the request fails.</exception>
        /// <exception cref="ArgumentException">Throw if the given <paramref name="movieIDs" /> has not set any IDs.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="movieIDs" /> is null.</exception>
        public Task<TraktResponse> ReportMovieAsync(TraktMovieIDs movieIDs, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(movieIDs);

            if (string.IsNullOrEmpty(movieIDs.BestID))
                throw new ArgumentException($"{nameof(movieIDs)} has not any IDs set", nameof(movieIDs));

            return ReportMovieAsync(movieIDs.BestID, reason, message, cancellationToken);
        }
    }
}
