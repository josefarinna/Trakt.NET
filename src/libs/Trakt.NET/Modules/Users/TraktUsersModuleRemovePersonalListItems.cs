namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Removes items from an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be removed from a personal list.</param>
        /// <param name="listIDOrSlug">The id or slug of the personal list, from which items should be removed.</param>
        /// <param name="listItemsRemovePost">An <see cref="TraktUserPersonalListItemsRemovePost" /> instance containing all shows, seasons, episodes and movies, which should be removed.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about which items were deleted and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsRemovePostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistremove">
        /// Trakt API Documentation: Users: Remove List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsRemovePostResponse>> RemovePersonalListItemsAsync(string usernameOrSlug, string listIDOrSlug,
            TraktUserPersonalListItemsRemovePost listItemsRemovePost, CancellationToken cancellationToken = default)
            => RemovePersonalListItemsImplAsync(usernameOrSlug, listIDOrSlug, listItemsRemovePost, cancellationToken);

        /// <summary>Removes items from an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be removed from a personal list.</param>
        /// <param name="traktListID">The Trakt-ID of the personal list, from which items should be removed.</param>
        /// <param name="listItemsRemovePost">An <see cref="TraktUserPersonalListItemsRemovePost" /> instance containing all shows, seasons, episodes and movies, which should be removed.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about which items were deleted and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsRemovePostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistremove">
        /// Trakt API Documentation: Users: Remove List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsRemovePostResponse>> RemovePersonalListItemsAsync(string usernameOrSlug, uint traktListID,
            TraktUserPersonalListItemsRemovePost listItemsRemovePost, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return RemovePersonalListItemsAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), listItemsRemovePost, cancellationToken);
        }

        /// <summary>Removes items from an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be removed from a personal list.</param>
        /// <param name="listIDs">The ids of the personal list, from which items should be removed.</param>
        /// <param name="listItemsRemovePost">An <see cref="TraktUserPersonalListItemsRemovePost" /> instance containing all shows, seasons, episodes and movies, which should be removed.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about which items were deleted and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsRemovePostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistremove">
        /// Trakt API Documentation: Users: Remove List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsRemovePostResponse>> RemovePersonalListItemsAsync(string usernameOrSlug, TraktListIDs listIDs,
            TraktUserPersonalListItemsRemovePost listItemsRemovePost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return RemovePersonalListItemsAsync(usernameOrSlug, listIDs.BestID, listItemsRemovePost, cancellationToken);
        }

        /// <summary>Removes items from an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be removed from a personal list.</param>
        /// <param name="list">The personal list, from which items should be removed.</param>
        /// <param name="listItemsRemovePost">An <see cref="TraktUserPersonalListItemsRemovePost" /> instance containing all shows, seasons, episodes and movies, which should be removed.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about which items were deleted and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsRemovePostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistremove">
        /// Trakt API Documentation: Users: Remove List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsRemovePostResponse>> RemovePersonalListItemsAsync(string usernameOrSlug, TraktList list,
            TraktUserPersonalListItemsRemovePost listItemsRemovePost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return RemovePersonalListItemsAsync(usernameOrSlug, list.IDs!, listItemsRemovePost, cancellationToken);
        }
    }
}
