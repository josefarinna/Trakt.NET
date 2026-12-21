namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to comments.
    /// <para>This module contains all methods of the <see href="https://docs.trakt.tv/reference/about-comments">Trakt API Documentation - Comments</see> section.</para>
    /// </summary>
    public sealed partial class TraktCommentsModule
    {
        private readonly TraktContext _context;

        internal TraktCommentsModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktResponse<TraktComment>> GetCommentImplAsync(uint commentID, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentSummaryGetRequest
            {
                Id = commentID,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktComment>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentItem>> GetCommentItemImplAsync(uint commentID, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentItemGetRequest
            {
                Id = commentID,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentItem>(_context, request, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktCommentLike>> GetCommentLikesImplAsync(uint commentID, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentLikesGetRequest
            {
                Id = commentID,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktCommentLike>(_context, request, (page, limit)
                => new CommentLikesGetRequest
                {
                    Id = commentID,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktPagedResponse<TraktUserComment>> GetRecentlyUpdatedCommentsImplAsync(TraktCommentType? commentType = null,
            TraktCommentObjectType? type = null, bool? includeReplies = null, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentsUpdatesGetRequest
            {
                CommentType = commentType,
                Type = type,
                IncludeReplies = includeReplies,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktUserComment>(_context, request, (page, limit)
                => new CommentsUpdatesGetRequest
                {
                    CommentType = commentType,
                    Type = type,
                    IncludeReplies = includeReplies,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                },
                cancellationToken);
        }

        private Task<TraktPagedResponse<TraktUserComment>> GetRecentlyCreatedCommentsImplAsync(TraktCommentType? commentType = null,
            TraktCommentObjectType? type = null, bool? includeReplies = null, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentsRecentGetRequest
            {
                CommentType = commentType,
                Type = type,
                IncludeReplies = includeReplies,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktUserComment>(_context, request, (page, limit)
                => new CommentsRecentGetRequest
                {
                    CommentType = commentType,
                    Type = type,
                    IncludeReplies = includeReplies,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktUserComment>> GetTrendingCommentsImplAsync(TraktCommentType? commentType = null,
            TraktCommentObjectType? type = null, bool? includeReplies = null, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentsTrendingGetRequest
            {
                CommentType = commentType,
                Type = type,
                IncludeReplies = includeReplies,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktUserComment>(_context, request, (page, limit)
                => new CommentsTrendingGetRequest
                {
                    CommentType = commentType,
                    Type = type,
                    IncludeReplies = includeReplies,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostMovieCommentImplAsync(TraktMovieCommentPost movieCommentPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentPostRequest
            {
                TraktCommentPost = movieCommentPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostShowCommentImplAsync(TraktShowCommentPost showCommentPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentPostRequest
            {
                TraktCommentPost = showCommentPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostSeasonCommentImplAsync(TraktSeasonCommentPost seasonCommentPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentPostRequest
            {
                TraktCommentPost = seasonCommentPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostEpisodeCommentImplAsync(TraktEpisodeCommentPost episodeCommentPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentPostRequest
            {
                TraktCommentPost = episodeCommentPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostListCommentImplAsync(TraktListCommentPost listCommentPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentPostRequest
            {
                TraktCommentPost = listCommentPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> UpdateCommentImplAsync(uint commentID, string? comment, bool? containsSpoiler = null,
            TraktCommentGif? gif = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktCommentUpdatePost
            {
                Comment = comment,
                Spoiler = containsSpoiler,
                Gif = gif
            };

            return UpdateCommentImplAsync(commentID, content, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> UpdateCommentImplAsync(uint commentID, TraktCommentUpdatePost commentUpdatePost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentUpdatePutRequest
            {
                Id = commentID,
                TraktCommentUpdatePost = commentUpdatePost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostCommentReplyImplAsync(uint commentID, string? comment, bool? containsSpoiler = null,
            TraktCommentGif? gif = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktCommentReplyPost
            {
                Comment = comment,
                Spoiler = containsSpoiler,
                Gif = gif
            };

            return PostCommentReplyImplAsync(commentID, content, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentPostResponse>> PostCommentReplyImplAsync(uint commentID, TraktCommentReplyPost commentReplyPost,
            CancellationToken cancellationToken = default)
        {
            var request = new CommentReplyPostRequest
            {
                Id = commentID,
                TraktCommentReplyPost = commentReplyPost
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentPostResponse>(_context, request, cancellationToken);
        }

        private Task<TraktResponse> DeleteCommentImplAsync(uint commentID, CancellationToken cancellationToken = default)
        {
            var request = new CommentDeleteRequest
            {
                Id = commentID
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> LikeCommentImplAsync(uint commentID, CancellationToken cancellationToken = default)
        {
            var request = new CommentLikePostRequest
            {
                Id = commentID
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> UnlikeCommentImplAsync(uint commentID, CancellationToken cancellationToken = default)
        {
            var request = new CommentUnlikeDeleteRequest
            {
                Id = commentID
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktComment>> GetCommentRepliesImplAsync(uint commentID, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentRepliesGetRequest
            {
                Id = commentID,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit,
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktComment>(_context, request, (page, limit)
                => new CommentRepliesGetRequest
                {
                    Id = commentID,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit,
                }, cancellationToken);
        }

        private Task<TraktResponse> ReportCommentImplAsync(uint commentID, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktReportPost
            {
                Reason = reason,
                Message = message
            };

            var request = new CommentReportPostRequest
            {
                Id = commentID,
                TraktReportPost = content
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCommentReactionSummary>> GetCommentReactionSummaryImplAsync(uint commentID, CancellationToken cancellationToken = default)
        {
            var request = new CommentReactionsSummaryGetRequest
            {
                Id = commentID
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCommentReactionSummary>(_context, request, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktCommentUserReaction>> GetCommentReactionsImplAsync(uint commentID, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new CommentReactionsGetRequest
            {
                Id = commentID,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktCommentUserReaction>(_context, request, (page, limit)
                => new CommentReactionsGetRequest
                {
                    Id = commentID,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktResponse> AddCommentReactionImplAsync(uint commentID, TraktReactionType reactionType, CancellationToken cancellationToken = default)
        {
            var request = new CommentReactionAddPostRequest
            {
                Id = commentID,
                Type = reactionType
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> RemoveCommentReactionImplAsync(uint commentID, TraktReactionType reactionType, CancellationToken cancellationToken = default)
        {
            var request = new CommentReactionRemoveDeleteRequest
            {
                Id = commentID,
                Type = reactionType
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }
    }
}
