namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Reorders an user's personal list items.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list items should be reordered.</param>
        /// <param name="listIDOrSlug">The id or slug of the list, for which the items should be reordered.</param>
        /// <param name="reorderedListItemsRank">A collection of list item ids. Represents the new order of an user's personal list items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated personal list items order.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktListItemsReorderPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreorder">
        /// Trakt API Documentation: Users: Reorder List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktListItemsReorderPostResponse>> ReorderPersonalListItemsAsync(string usernameOrSlug, string listIDOrSlug,
            List<uint> reorderedListItemsRank, CancellationToken cancellationToken = default)
            => ReorderPersonalListItemsImplAsync(usernameOrSlug, listIDOrSlug, reorderedListItemsRank, cancellationToken);

        /// <summary>Reorders an user's personal list items.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list items should be reordered.</param>
        /// <param name="traktListID">The Trakt-ID of the list, for which the items should be reordered.</param>
        /// <param name="reorderedListItemsRank">A collection of list item ids. Represents the new order of an user's personal list items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated personal list items order.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktListItemsReorderPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreorder">
        /// Trakt API Documentation: Users: Reorder List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse<TraktListItemsReorderPostResponse>> ReorderPersonalListItemsAsync(string usernameOrSlug, uint traktListID,
            List<uint> reorderedListItemsRank, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));
            
            return ReorderPersonalListItemsAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), reorderedListItemsRank, cancellationToken);
        }

        /// <summary>Reorders an user's personal list items.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list items should be reordered.</param>
        /// <param name="listIDs">The ids of the list, for which the items should be reordered.</param>
        /// <param name="reorderedListItemsRank">A collection of list item ids. Represents the new order of an user's personal list items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated personal list items order.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktListItemsReorderPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreorder">
        /// Trakt API Documentation: Users: Reorder List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktListItemsReorderPostResponse>> ReorderPersonalListItemsAsync(string usernameOrSlug, TraktListIDs listIDs,
            List<uint> reorderedListItemsRank, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return ReorderPersonalListItemsAsync(usernameOrSlug, listIDs.BestID, reorderedListItemsRank, cancellationToken);
        }

        /// <summary>Reorders an user's personal list items.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list items should be reordered.</param>
        /// <param name="list">The list, for which the items should be reordered.</param>
        /// <param name="reorderedListItemsRank">A collection of list item ids. Represents the new order of an user's personal list items.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated personal list items order.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktListItemsReorderPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistreorder">
        /// Trakt API Documentation: Users: Reorder List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse<TraktListItemsReorderPostResponse>> ReorderPersonalListItemsAsync(string usernameOrSlug, TraktList list,
            List<uint> reorderedListItemsRank, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return ReorderPersonalListItemsAsync(usernameOrSlug, list.IDs!, reorderedListItemsRank, cancellationToken);
        }
    }
}
