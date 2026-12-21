namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Deletes an user's personal list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list should be deleted.</param>
        /// <param name="listIDOrSlug">The id or slug of the list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserslistslistdelete">
        /// Trakt API Documentation: Users: List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        public Task<TraktResponse> DeletePersonalListAsync(string usernameOrSlug, string listIDOrSlug, CancellationToken cancellationToken = default)
            => DeletePersonalListImplAsync(usernameOrSlug, listIDOrSlug, cancellationToken);

        /// <summary>Deletes an user's personal list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list should be deleted.</param>
        /// <param name="traktListID">The Trakt-ID of the list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserslistslistdelete">
        /// Trakt API Documentation: Users: List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> DeletePersonalListAsync(string usernameOrSlug, uint traktListID, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return DeletePersonalListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Deletes an user's personal list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list should be deleted.</param>
        /// <param name="listIDs">The ids of the list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserslistslistdelete">
        /// Trakt API Documentation: Users: List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> DeletePersonalListAsync(string usernameOrSlug, TraktListIDs listIDs, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);
            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return DeletePersonalListAsync(usernameOrSlug, listIDs.BestID, cancellationToken);
        }

        /// <summary>Deletes an user's personal list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list should be deleted.</param>
        /// <param name="list">The list, which should be deleted. See also <seealso cref="TraktList" />.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserslistslistdelete">
        /// Trakt API Documentation: Users: List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> DeletePersonalListAsync(string usernameOrSlug, TraktList list, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return DeletePersonalListAsync(usernameOrSlug, list.IDs!, cancellationToken);
        }
    }
}
