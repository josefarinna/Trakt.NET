namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Update the notes on a single list item.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list item should be updated.</param>
        /// <param name="listIDOrSlug">The id or slug of the list, for which the item should be updated.</param>
        /// <param name="listItemID">The id of the list item which should be updated.</param>
        /// <param name="notes">The new list item's notes value. Can be null to delete the content of the notes.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserslistslistupdateitem">
        /// Trakt API Documentation: Users: Update List Item
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> UpdatePersonalListItemAsync(string usernameOrSlug, string listIDOrSlug,
            uint listItemID, string? notes = null, CancellationToken cancellationToken = default)
            => UpdatePersonalListItemImplAsync(usernameOrSlug, listIDOrSlug, listItemID, notes, cancellationToken);

        /// <summary>Update the notes on a single list item.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list item should be updated.</param>
        /// <param name="traktListID">The Trakt-ID of the list, for which the item should be updated.</param>
        /// <param name="listItemID">The id of the list item which should be updated.</param>
        /// <param name="notes">The new list item's notes value. Can be null to delete the content of the notes.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserslistslistupdateitem">
        /// Trakt API Documentation: Users: Update List Item
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> UpdatePersonalListItemAsync(string usernameOrSlug, uint traktListID,
            uint listItemID, string? notes = null, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return UpdatePersonalListItemAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), listItemID, notes, cancellationToken);
        }

        /// <summary>Update the notes on a single list item.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list item should be updated.</param>
        /// <param name="listIDs">The ids of the list, for which the item should be updated.</param>
        /// <param name="listItemID">The id of the list item which should be updated.</param>
        /// <param name="notes">The new list item's notes value. Can be null to delete the content of the notes.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserslistslistupdateitem">
        /// Trakt API Documentation: Users: Update List Item
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> UpdatePersonalListItemAsync(string usernameOrSlug, TraktListIDs listIDs,
            uint listItemID, string? notes = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return UpdatePersonalListItemAsync(usernameOrSlug, listIDs.BestID, listItemID, notes, cancellationToken);
        }

        /// <summary>Update the notes on a single list item.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for which the personal list item should be updated.</param>
        /// <param name="list">The list, for which the item should be updated.</param>
        /// <param name="listItemID">The id of the list item which should be updated.</param>
        /// <param name="notes">The new list item's notes value. Can be null to delete the content of the notes.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="TraktResponse" />.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserslistslistupdateitem">
        /// Trakt API Documentation: Users: Update List Item
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> UpdatePersonalListItemAsync(string usernameOrSlug, TraktList list,
            uint listItemID, string? notes = null, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);

            return UpdatePersonalListItemAsync(usernameOrSlug, list.IDs!, listItemID, notes, cancellationToken);
        }
    }
}
