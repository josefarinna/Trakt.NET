namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Adds items to an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be added to a personal list.</param>
        /// <param name="listIDOrSlug">The id or slug of the personal list, to which items should be added.</param>
        /// <param name="listItemsPost">An <see cref="TraktUserPersonalListItemsPost" /> instance containing all shows, seasons, episodes and movies, which should be added.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing  information about which items were added, existing and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistadd">
        /// Trakt API Documentation: Users: List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsPostResponse>> AddPersonalListItemsAsync(string usernameOrSlug, string listIDOrSlug,
            TraktUserPersonalListItemsPost listItemsPost, CancellationToken cancellationToken = default)
            => AddPersonalListItemsImplAsync(usernameOrSlug, listIDOrSlug, listItemsPost, cancellationToken);

        /// <summary>Adds items to an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be added to a personal list.</param>
        /// <param name="traktListID">The Trakt-ID of the personal list, to which items should be added.</param>
        /// <param name="listItemsPost">An <see cref="TraktUserPersonalListItemsPost" /> instance containing all shows, seasons, episodes and movies, which should be added.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing  information about which items were added, existing and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistadd">
        /// Trakt API Documentation: Users: List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsPostResponse>> AddPersonalListItemsAsync(string usernameOrSlug, uint traktListID,
            TraktUserPersonalListItemsPost listItemsPost, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return AddPersonalListItemsAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), listItemsPost, cancellationToken);
        }

        /// <summary>Adds items to an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be added to a personal list.</param>
        /// <param name="listIDs">The ids of the personal list, to which items should be added.</param>
        /// <param name="listItemsPost">An <see cref="TraktUserPersonalListItemsPost" /> instance containing all shows, seasons, episodes and movies, which should be added.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing  information about which items were added, existing and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistadd">
        /// Trakt API Documentation: Users: List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsPostResponse>> AddPersonalListItemsAsync(string usernameOrSlug, TraktListIDs listIDs,
            TraktUserPersonalListItemsPost listItemsPost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return AddPersonalListItemsAsync(usernameOrSlug, listIDs.BestID, listItemsPost, cancellationToken);
        }

        /// <summary>Adds items to an user's personal list. Accepts shows, seasons, episodes and movies.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which items should be added to a personal list.</param>
        /// <param name="list">The personal list, to which items should be added.</param>
        /// <param name="listItemsPost">An <see cref="TraktUserPersonalListItemsPost" /> instance containing all shows, seasons, episodes and movies, which should be added.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing  information about which items were added, existing and not found.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktUserPersonalListItemsPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserslistslistadd">
        /// Trakt API Documentation: Users: List Items
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse<TraktUserPersonalListItemsPostResponse>> AddPersonalListItemsAsync(string usernameOrSlug, TraktList list,
            TraktUserPersonalListItemsPost listItemsPost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return AddPersonalListItemsAsync(usernameOrSlug, list.IDs!, listItemsPost, cancellationToken);
        }
    }
}
