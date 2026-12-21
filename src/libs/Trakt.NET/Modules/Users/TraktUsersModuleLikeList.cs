namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Likes an user's list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be liked.</param>
        /// <param name="listIDOrSlug">The id or slug of the list, which should be liked.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistlike">
        /// Trakt API Documentation: Users: List Like
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> LikeListAsync(string usernameOrSlug, string listIDOrSlug, CancellationToken cancellationToken = default)
            => LikeListImplAsync(usernameOrSlug, listIDOrSlug, cancellationToken);

        /// <summary>Likes an user's list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be liked.</param>
        /// <param name="traktListID">The Trakt-ID of the list, which should be liked.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistlike">
        /// Trakt API Documentation: Users: List Like
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> LikeListAsync(string usernameOrSlug, uint traktListID, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return LikeListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Likes an user's list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be liked.</param>
        /// <param name="listIDs">The ids of the list, which should be liked.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistlike">
        /// Trakt API Documentation: Users: List Like
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> LikeListAsync(string usernameOrSlug, TraktListIDs listIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return LikeListAsync(usernameOrSlug, listIDs.BestID, cancellationToken);
        }

        /// <summary>Likes an user's list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the list should be liked.</param>
        /// <param name="list">The list, which should be liked.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistlike">
        /// Trakt API Documentation: Users: List Like
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> LikeListAsync(string usernameOrSlug, TraktList list, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);
            
            return LikeListAsync(usernameOrSlug, list.IDs!, cancellationToken);
        }
    }
}
