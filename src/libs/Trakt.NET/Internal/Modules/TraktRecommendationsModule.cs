namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to recommendations.
    /// <para>This module contains all methods of the "Trakt API Documentation - Recommendations" section.</para>
    /// </summary>
    public sealed partial class TraktRecommendationsModule
    {
        private readonly TraktContext _context;

        internal TraktRecommendationsModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktPagedResponse<TraktRecommendedMovie>> GetMovieRecommendationsImplAsync(bool? ignoreCollected = null, bool? ignoreWatchlisted = null,
            TraktExtendedInfo? extendedInfo = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new UserMovieRecommendationsGetRequest
            {
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit,
                IgnoreCollected = ignoreCollected,
                IgnoreWatchlisted = ignoreWatchlisted
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktRecommendedMovie>(_context, request, (page, limit)
                => new UserMovieRecommendationsGetRequest
                {
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit,
                    IgnoreCollected = ignoreCollected,
                    IgnoreWatchlisted = ignoreWatchlisted
                }, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktRecommendedShow>> GetShowRecommendationsImplAsync(bool? ignoreCollected = null, bool? ignoreWatchlisted = null,
            TraktExtendedInfo? extendedInfo = null, uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new UserShowRecommendationsGetRequest
            {
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit,
                IgnoreCollected = ignoreCollected,
                IgnoreWatchlisted = ignoreWatchlisted
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktRecommendedShow>(_context, request, (page, limit)
                => new UserShowRecommendationsGetRequest
                {
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit,
                    IgnoreCollected = ignoreCollected,
                    IgnoreWatchlisted = ignoreWatchlisted
                }, cancellationToken);
        }

        private Task<TraktResponse<TraktRecommendedPeople>> GetPeopleRecommendationsImplAsync(CancellationToken cancellationToken = default)
        {
            var request = new UserPeopleRecommendationsGetRequest();

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktRecommendedPeople>(_context, request, cancellationToken);
        }

        private Task<TraktResponse> HideMovieRecommendationImplAsync(string movieIDOrSlug, CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteNoContentRequestAsync(_context, new UserRecommendationHideMovieDeleteRequest
            {
                Id = movieIDOrSlug
            },
            cancellationToken);
        }

        private Task<TraktResponse> HideShowRecommendationImplAsync(string showIDOrSlug, CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteNoContentRequestAsync(_context, new UserRecommendationHideShowDeleteRequest
            {
                Id = showIDOrSlug
            },
            cancellationToken);
        }

        private Task<TraktResponse> HidePersonRecommendationImplAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteNoContentRequestAsync(_context, new UserRecommendationHidePersonPostRequest
            {
                Id = personIDOrSlug
            },
            cancellationToken);
        }

        private Task<TraktResponse> UnhidePersonRecommendationImplAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteNoContentRequestAsync(_context, new UserRecommendationUnhidePersonDeleteRequest
            {
                Id = personIDOrSlug
            },
            cancellationToken);
        }
    }
}
