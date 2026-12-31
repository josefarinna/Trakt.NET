namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to people.
    /// <para>This module contains all methods of the "Trakt API Documentation - People" section.</para>
    /// </summary>
    public sealed partial class TraktPeopleModule
    {
        private readonly TraktContext _context;

        internal TraktPeopleModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktPagedResponse<uint>> GetRecentlyUpdatedPeopleIDsImplAsync(DateTime? startDate = null, uint? page = null, uint? limit = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PeopleRecentlyUpdatedIDsGetRequest
            {
                StartDate = startDate,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<uint>(_context, request, (page, limit)
                => new PeopleRecentlyUpdatedIDsGetRequest
                {
                    StartDate = startDate,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktRecentlyUpdatedPerson>> GetRecentlyUpdatedPeopleImplAsync(DateTime? startDate = null, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new PeopleRecentlyUpdatedGetRequest
            {
                StartDate = startDate,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktRecentlyUpdatedPerson>(_context, request, (page, limit)
                => new PeopleRecentlyUpdatedGetRequest
                {
                    StartDate = startDate,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktResponse<TraktPerson>> GetPersonImplAsync(string personIDOrSlug, string? language = null,
                                                                    TraktExtendedInfo? extendedInfo = null,
                                                                    CancellationToken cancellationToken = default)
        {
            var request = new PersonSummaryGetRequest
            {
                Id = personIDOrSlug,
                Language = language,
                ExtendedInfo = extendedInfo,
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktPerson>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktPersonMovieCredits>> GetPersonMovieCreditsImplAsync(string personIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteSingleItemRequestAsync<TraktPersonMovieCredits>(_context, new PersonMovieCreditsGetRequest
            {
                Id = personIDOrSlug,
                ExtendedInfo = extendedInfo
            },
            cancellationToken);
        }

        private Task<TraktResponse<TraktPersonShowCredits>> GetPersonShowCreditsImplAsync(string personIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            return RequestHandler.ExecuteSingleItemRequestAsync<TraktPersonShowCredits>(_context, new PersonShowCreditsGetRequest
            {
                Id = personIDOrSlug,
                ExtendedInfo = extendedInfo
            },
            cancellationToken);
        }

        private Task<TraktPagedResponse<TraktPersonShowEpisodeCredit>> GetPersonShowEpisodeCreditsImplAsync(
            string personIDOrSlug, string showIDOrSlug, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new PersonShowEpisodeCreditsGetRequest
            {
                Id = personIDOrSlug,
                ShowId = showIDOrSlug,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktPersonShowEpisodeCredit>(_context, request, (nextPage, nextLimit)
                => new PersonShowEpisodeCreditsGetRequest
                {
                    Id = personIDOrSlug,
                    ShowId = showIDOrSlug,
                    ExtendedInfo = extendedInfo,
                    Page = nextPage,
                    Limit = nextLimit
                }, cancellationToken);
        }

        private Task<TraktListResponse<TraktPersonAward>> GetPersonAwardsImplAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
        {
            var request = new PersonAwardsGetRequest
            {
                Id = personIDOrSlug
            };

            return RequestHandler.ExecuteListRequestAsync<TraktPersonAward>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktFollowedPerson>> FollowPersonImplAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
        {
            var request = new PersonFollowPostRequest
            {
                Id = personIDOrSlug
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktFollowedPerson>(_context, request, cancellationToken);
        }

        private Task<TraktResponse> UnfollowPersonImplAsync(string personIDOrSlug, CancellationToken cancellationToken = default)
        {
            var request = new PersonUnfollowDeleteRequest
            {
                Id = personIDOrSlug
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> ReportPersonImplAsync(string personIDOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktReportPost
            {
                Reason = reason,
                Message = message
            };

            var request = new PersonReportPostRequest
            {
                Id = personIDOrSlug,
                TraktReportPost = content
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }
    }
}
