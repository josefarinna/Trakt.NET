namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to lists.
    /// <para>This module contains all methods of the "Trakt API Documentation - Lists" section.</para>
    /// </summary>
    public sealed partial class TraktListsModule
    {
        private readonly TraktContext _context;

        internal TraktListsModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktPagedResponse<TraktTrendingList>> GetTrendingListsImplAsync(TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new ListsTrendingGetRequest
            {
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktTrendingList>(_context, request, (page, limit)
                => new ListsTrendingGetRequest
                {
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktPagedResponse<TraktPopularList>> GetPopularListsImplAsync(TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new ListsPopularGetRequest
            {
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktPopularList>(_context, request, (page, limit)
                => new ListsPopularGetRequest
                {
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktResponse<TraktList>> GetListImplAsync(string listIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            var request = new SingleListGetRequest
            {
                Id = listIDOrSlug,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktList>(_context, request, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktComment>> GetListCommentsImplAsync(string listIDOrSlug, TraktCommentSortOrder? commentSortOrder = null,
            TraktExtendedInfo? extendedInfo = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new ListCommentsGetRequest
            {
                Id = listIDOrSlug,
                Sort = commentSortOrder,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktComment>(_context, request, (page, limit)
                => new ListCommentsGetRequest
                {
                    Id = listIDOrSlug,
                    Sort = commentSortOrder,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktPagedResponse<TraktListItem>> GetListItemsImplAsync(string listIDOrSlug, TraktListItemType? listItemType = null,
            TraktFilter? filter = null, TraktExtendedInfo? extendedInfo = null, uint? page = null, uint? limit = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentValidator.ThrowIfNull(page);
            ArgumentValidator.ThrowIfNull(limit);

            var request = new ListItemsGetRequest
            {
                Id = listIDOrSlug,
                Type = listItemType,
                ExtendedInfo = extendedInfo,
                Filter = filter,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktListItem>(_context, request, (page, limit)
                => new ListItemsGetRequest
                {
                    Id = listIDOrSlug,
                    Type = listItemType,
                    ExtendedInfo = extendedInfo,
                    Filter = filter,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktPagedResponse<TraktListLike>> GetListLikesImplAsync(string listIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new ListLikesGetRequest
            {
                Id = listIDOrSlug,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktListLike>(_context, request, (page, limit)
                => new ListLikesGetRequest
                {
                    Id = listIDOrSlug,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktResponse> LikeListImplAsync(string listIDOrSlug, CancellationToken cancellationToken = default)
        {
            var request = new ListLikePostRequest
            {
                Id = listIDOrSlug
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> UnlikeListImplAsync(string listIDOrSlug, CancellationToken cancellationToken = default)
        {
            var request = new ListUnlikeDeleteRequest
            {
                Id = listIDOrSlug
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> ReportListImplAsync(string listIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktReportPost
            {
                Reason = reason,
                Message = message
            };

            var request = new ListReportPostRequest
            {
                Id = listIDOrSlug,
                TraktReportPost = content
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }
    }
}
