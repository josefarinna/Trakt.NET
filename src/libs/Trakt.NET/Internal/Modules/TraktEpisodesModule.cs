namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to episodes.
    /// <para>This module contains all methods of the "Trakt API Documentation - Episodes" section.</para>
    /// </summary>
    public sealed partial class TraktEpisodesModule
    {
        private readonly TraktContext _context;

        internal TraktEpisodesModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktResponse<TraktEpisode>> GetEpisodeImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ExtendedInfo = extendedInfo
            };
                
            return RequestHandler.ExecuteSingleItemRequestAsync<TraktEpisode>(_context, request, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktComment>> GetEpisodeCommentsImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktCommentSortOrder? commentSortOrder = null, TraktExtendedInfo? extendedInfo = null, string? language = null, uint? page = null, uint? limit = null,
            CancellationToken cancellationToken = default)
        {
            var request = new EpisodeCommentsGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                SortOrder = commentSortOrder,
                ExtendedInfo = extendedInfo,
                Language = language,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktComment>(_context, request, (page, limit)
                => new EpisodeCommentsGetRequest
                {
                    ShowId = showIDOrSlug,
                    SeasonNumber = seasonNumber,
                    EpisodeNumber = episodeNumber,
                    SortOrder = commentSortOrder,
                    ExtendedInfo = extendedInfo,
                    Language = language,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktPagedResponse<TraktList>> GetEpisodeListsImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktListType? listType = null, TraktListSortOrder? listSortOrder = null, TraktExtendedInfo? extendedInfo = null,
            uint? page = null, uint? limit = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeListsGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ListType = listType,
                SortOrder = listSortOrder,
                ExtendedInfo = extendedInfo,
                Page = page,
                Limit = limit
            };

            return RequestHandler.ExecutePagedListRequestAsync<TraktList>(_context, request, (page, limit)
                => new EpisodeListsGetRequest
                {
                    ShowId = showIDOrSlug,
                    SeasonNumber = seasonNumber,
                    EpisodeNumber = episodeNumber,
                    ListType = listType,
                    SortOrder = listSortOrder,
                    ExtendedInfo = extendedInfo,
                    Page = page,
                    Limit = limit
                }, cancellationToken);
        }

        private Task<TraktResponse<TraktCastAndCrew>> GetEpisodePeopleImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodePeopleGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCastAndCrew>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktRating>> GetEpisodeRatingsImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeRatingsGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktRating>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktEpisodeStatistics>> GetEpisodeStatisticsImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            CancellationToken cancellationToken = default)
        {
            var request = new EpisodeStatisticsGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<TraktEpisodeStatistics>(_context, request, cancellationToken);
        }

        private Task<TraktListResponse<TraktEpisodeTranslation>> GetEpisodeTranslationsImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            string? language = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeTranslationsGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                Language = language
            };

            return RequestHandler.ExecuteListRequestAsync<TraktEpisodeTranslation>(_context, request, cancellationToken);
        }

        private Task<TraktListResponse<TraktVideo>> GetEpisodeVideosImplAsync(string movieIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeVideosGetRequest
            {
                ShowId = movieIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteListRequestAsync<TraktVideo>(_context, request, cancellationToken);
        }

        private Task<TraktListResponse<TraktUser>> GetEpisodeWatchingUsersImplAsync(string showIDOrSlug, uint seasonNumber, uint episodeNumber,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeWatchingGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteListRequestAsync<TraktUser>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<Dictionary<string, TraktWatchnowSources>>> GetEpisodeWatchnowImplAsync(
            string showIDOrSlug, uint seasonNumber, uint episodeNumber, string country, bool? links = null,
            TraktExtendedInfo? extendedInfo = null, CancellationToken cancellationToken = default)
        {
            var request = new EpisodeWatchnowGetRequest
            {
                ShowId = showIDOrSlug,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                Country = country,
                Links = links,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<Dictionary<string, TraktWatchnowSources>>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<Dictionary<string, TraktWatchnowSources>>> GetEpisodeByIDWatchnowImplAsync(
            string globalEpisodeID, string country, bool? links = null, TraktExtendedInfo? extendedInfo = null,
            CancellationToken cancellationToken = default)
        {
            var request = new EpisodeByIDWatchnowGetRequest
            {
                Id = globalEpisodeID,
                Country = country,
                Links = links,
                ExtendedInfo = extendedInfo
            };

            return RequestHandler.ExecuteSingleItemRequestAsync<Dictionary<string, TraktWatchnowSources>>(_context, request, cancellationToken);
        }

        private Task<TraktResponse> ReportEpisodeImplAsync(string episodeIdOrSlug, TraktReason reason, string? message = null, CancellationToken cancellationToken = default)
        {
            var content = new TraktReportPost
            {
                Reason = reason,
                Message = message
            };

            var request = new EpisodeReportPostRequest
            {
                Id = episodeIdOrSlug,
                TraktReportPost = content
            };

            return RequestHandler.ExecuteNoContentRequestAsync(_context, request, cancellationToken);
        }
    }
}
