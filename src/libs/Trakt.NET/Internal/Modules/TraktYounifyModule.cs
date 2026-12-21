namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to Younify connections.
    /// <para>This module contains all methods of the "Trakt API Documentation - Younify" section.</para>
    /// </summary>
    public sealed partial class TraktYounifyModule
    {
        private readonly TraktContext _context;

        internal TraktYounifyModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktListResponse<TraktYounifyConnection>> GetConnectionsImplAsync(CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteListRequestAsync<TraktYounifyConnection>(_context, new YounifyConnectionsGetRequest(), cancellationToken);

        private Task<TraktResponse<TraktYounifyConnectResponse>> ConnectImplAsync(TraktYounifyConnectPost post, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<TraktYounifyConnectResponse>(_context, new YounifyConnectPostRequest { TraktYounifyConnectPost = post }, cancellationToken);

        private Task<TraktResponse> RefreshServiceImplAsync(TraktYounifyRefreshServicePost post, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new YounifyRefreshServicePostRequest { TraktYounifyRefreshServicePost = post }, cancellationToken);

        private Task<TraktResponse> RefreshImplAsync(string serviceID, TraktYounifyRefreshPost? post = null, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new YounifyRefreshPostRequest { ServiceId = serviceID, TraktYounifyRefreshPost = post }, cancellationToken);

        private Task<TraktResponse> RefreshAllImplAsync(string serviceID, bool allData = true, TraktYounifyRefreshPost? post = null, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new YounifyRefreshAllPostRequest { ServiceId = serviceID, AllData = allData, TraktYounifyRefreshPost = post }, cancellationToken);

        private Task<TraktResponse> DisconnectImplAsync(string serviceID, CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteNoContentRequestAsync(_context, new YounifyDisconnectDeleteRequest { ServiceId = serviceID }, cancellationToken);
    }
}
