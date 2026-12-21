namespace TraktNET
{
    public sealed partial class TraktUsersModule
    {
        /// <summary>Gets a user's smart lists.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart lists should be queried.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktListResponse{TResponseContentType}" /> containing the queried smart lists.
        /// <para>See also <seealso cref="TraktListResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is optional.
        /// <para><see href="https://docs.trakt.tv/reference/getuserssmartlistspersonal">
        /// Trakt API Documentation: Users: Smart Lists
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktListResponse<TraktSmartList>> GetSmartListsAsync(string usernameOrSlug, CancellationToken cancellationToken = default)
            => GetSmartListsImplAsync(usernameOrSlug, cancellationToken);

        /// <summary>Creates a new smart list for a user.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be created.</param>
        /// <param name="smartListPost">An <see cref="TraktSmartListPost" /> instance containing the data about the list to be created.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully created smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartListPostResponse" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/postuserssmartlistscreate">
        /// Trakt API Documentation: Users: Smart Lists
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktSmartListPostResponse>> CreateSmartListAsync(string usernameOrSlug, TraktSmartListPost smartListPost,
            CancellationToken cancellationToken = default)
            => CreateSmartListImplAsync(usernameOrSlug, smartListPost, cancellationToken);

        /// <summary>Gets a user's single smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be queried.</param>
        /// <param name="listIDOrSlug">The id or slug of the smart list, which should be queried.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is optional.
        /// <para><see href="https://docs.trakt.tv/reference/getuserssmartlistssmartlistsummary">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktSmartList>> GetSmartListAsync(string usernameOrSlug, string listIDOrSlug,
            CancellationToken cancellationToken = default)
            => GetSmartListImplAsync(usernameOrSlug, listIDOrSlug, cancellationToken);

        /// <summary>Gets a user's single smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be queried.</param>
        /// <param name="traktListID">The Trakt-ID of the smart list, which should be queried.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is optional.
        /// <para><see href="https://docs.trakt.tv/reference/getuserssmartlistssmartlistsummary">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse<TraktSmartList>> GetSmartListAsync(string usernameOrSlug, uint traktListID,
            CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return GetSmartListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Gets a user's single smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be queried.</param>
        /// <param name="listIDs">The ids of the smart list, which should be queried.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is optional.
        /// <para><see href="https://docs.trakt.tv/reference/getuserssmartlistssmartlistsummary">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktSmartList>> GetSmartListAsync(string usernameOrSlug, TraktListIDs listIDs,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return GetSmartListAsync(usernameOrSlug, listIDs.BestID, cancellationToken);
        }

        /// <summary>Gets a user's single smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be queried.</param>
        /// <param name="list">The smart list, which should be queried.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is optional.
        /// <para><see href="https://docs.trakt.tv/reference/getuserssmartlistssmartlistsummary">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse<TraktSmartList>> GetSmartListAsync(string usernameOrSlug, TraktSmartList list,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);
            return GetSmartListAsync(usernameOrSlug, list.IDs!, cancellationToken);
        }

        /// <summary>Updates a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be updated.</param>
        /// <param name="listIDOrSlug">The id or slug of the smart list, which should be updated.</param>
        /// <param name="smartListPost">An <see cref="TraktSmartListPost" /> instance containing the data about the list to be updated.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserssmartlistssmartlistupdate">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse<TraktSmartList>> UpdateSmartListAsync(string usernameOrSlug, string listIDOrSlug,
            TraktSmartListPost smartListPost, CancellationToken cancellationToken = default)
            => UpdateSmartListImplAsync(usernameOrSlug, listIDOrSlug, smartListPost, cancellationToken);

        /// <summary>Updates a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be updated.</param>
        /// <param name="traktListID">The Trakt-ID of the smart list, which should be updated.</param>
        /// <param name="smartListPost">An <see cref="TraktSmartListPost" /> instance containing the data about the list to be updated.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserssmartlistssmartlistupdate">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse<TraktSmartList>> UpdateSmartListAsync(string usernameOrSlug, uint traktListID,
            TraktSmartListPost smartListPost, CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return UpdateSmartListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), smartListPost, cancellationToken);
        }

        /// <summary>Updates a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be updated.</param>
        /// <param name="listIDs">The ids of the smart list, which should be updated.</param>
        /// <param name="smartListPost">An <see cref="TraktSmartListPost" /> instance containing the data about the list to be updated.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserssmartlistssmartlistupdate">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse<TraktSmartList>> UpdateSmartListAsync(string usernameOrSlug, TraktListIDs listIDs,
            TraktSmartListPost smartListPost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return UpdateSmartListAsync(usernameOrSlug, listIDs.BestID, smartListPost, cancellationToken);
        }

        /// <summary>Updates a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be updated.</param>
        /// <param name="list">The smart list, which should be updated.</param>
        /// <param name="smartListPost">An <see cref="TraktSmartListPost" /> instance containing the data about the list to be updated.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing information about the successfully updated smart list.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktSmartList" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/putuserssmartlistssmartlistupdate">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktPostValidationException">Thrown, if validation of post data fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse<TraktSmartList>> UpdateSmartListAsync(string usernameOrSlug, TraktSmartList list,
            TraktSmartListPost smartListPost, CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);
            return UpdateSmartListAsync(usernameOrSlug, list.IDs!, smartListPost, cancellationToken);
        }

        /// <summary>Deletes a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be deleted.</param>
        /// <param name="listIDOrSlug">The id or slug of the smart list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A response containing no content.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserssmartlistssmartlistdelete">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        public Task<TraktResponse> DeleteSmartListAsync(string usernameOrSlug, string listIDOrSlug,
            CancellationToken cancellationToken = default)
            => DeleteSmartListImplAsync(usernameOrSlug, listIDOrSlug, cancellationToken);

        /// <summary>Deletes a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be deleted.</param>
        /// <param name="traktListID">The Trakt-ID of the smart list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A response containing no content.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserssmartlistssmartlistdelete">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="traktListID"/> is 0.</exception>
        public Task<TraktResponse> DeleteSmartListAsync(string usernameOrSlug, uint traktListID,
            CancellationToken cancellationToken = default)
        {
            if (traktListID == 0)
                throw new ArgumentException("list id must not be 0", nameof(traktListID));

            return DeleteSmartListAsync(usernameOrSlug, traktListID.ToInvariantCultureString(), cancellationToken);
        }

        /// <summary>Deletes a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be deleted.</param>
        /// <param name="listIDs">The ids of the smart list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A response containing no content.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserssmartlistssmartlistdelete">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="listIDs"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if the given <paramref name="listIDs"/> has not any ids set.</exception>
        public Task<TraktResponse> DeleteSmartListAsync(string usernameOrSlug, TraktListIDs listIDs,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(listIDs);

            if (string.IsNullOrEmpty(listIDs.BestID))
                throw new ArgumentException($"{nameof(listIDs)} has not any ids set", nameof(listIDs));

            return DeleteSmartListAsync(usernameOrSlug, listIDs.BestID, cancellationToken);
        }

        /// <summary>Deletes a user's smart list.</summary>
        /// <param name="usernameOrSlug">The username or slug of the user, for whom the smart list should be deleted.</param>
        /// <param name="list">The smart list, which should be deleted.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be caught.</para>
        /// </param>
        /// <returns>A response containing no content.</returns>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://docs.trakt.tv/reference/deleteuserssmartlistssmartlistdelete">
        /// Trakt API Documentation: Users: Smart List
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiException">Thrown, if the request fails.</exception>
        /// <exception cref="TraktRequestValidationException">Thrown, if validation of request data fails.</exception>
        /// <exception cref="ArgumentNullException">Thrown, if the given <paramref name="list"/> is null.</exception>
        public Task<TraktResponse> DeleteSmartListAsync(string usernameOrSlug, TraktSmartList list,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(list);
            return DeleteSmartListAsync(usernameOrSlug, list.IDs!, cancellationToken);
        }
    }
}
