namespace TraktNET
{
    /// <summary>
    /// Provides access to OAuth and device authentication and authorization.
    /// <para>This module contains all methods of the <see href="https://docs.trakt.tv/reference/auth">Trakt API Documentation - Authentication</see> section</para>
    /// </summary>
    public sealed partial class TraktAuthModule
    {
        private readonly TraktContext _context;

        internal TraktAuthModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private string CreateAuthorizationUrlCore(string clientID, string redirectUri, string? state = null,
            bool? showSignupPage = null, bool? forceLoginPrompt = null, string? codeChallenge = null, string? codeChallengeMethod = null)
            => RequestHandler.CreateAuthorizationUrl(_context, clientID, redirectUri, state, showSignupPage, forceLoginPrompt, codeChallenge, codeChallengeMethod);

        private string CreateAuthorizationUrlWithDefaultStateCore(string clientID, string redirectUri,
            bool? showSignupPage = null, bool? forceLoginPrompt = null, string? codeChallenge = null, string? codeChallengeMethod = null)
        {
            // Each URL gets a new state, so that no state is used for two authorizations.
            string state = TraktPkce.GenerateCodeVerifier();
            string authorizationUrl = CreateAuthorizationUrlCore(clientID, redirectUri, state, showSignupPage, forceLoginPrompt, codeChallenge, codeChallengeMethod);

            // The state is only stored for a created URL: invalid arguments keep the state of the last URL.
            _context.AntiForgeryToken = state;

            return authorizationUrl;
        }

        private Task<TraktResponse<TraktAuthorization>> GetAuthorizationImplAsync(string code, string? codeVerifier, string clientID, string? clientSecret, string redirectUri, CancellationToken cancellationToken = default)
        {
            var traktAuthorizationPost = new TraktAuthorizationPost
            {
                Code = code,
                CodeVerifier = codeVerifier,
                ClientID = clientID,
                ClientSecret = clientSecret,
                RedirectUri = redirectUri
            };

            var request = new AuthorizationRequest
            {
                TraktAuthorizationPost = traktAuthorizationPost,
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationTokenRequest = true }
            };

            return RequestHandler.GetAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationImplAsync(string refreshToken, string clientID, string? clientSecret, string redirectUri, CancellationToken cancellationToken = default)
        {
            var traktAuthorizationRefreshPost = new TraktAuthorizationRefreshPost
            {
                ClientID = clientID,
                ClientSecret = clientSecret,
                RedirectUri = redirectUri,
                RefreshToken = refreshToken
            };

            var request = new AuthorizationRefreshRequest
            {
                TraktAuthorizationRefreshPost = traktAuthorizationRefreshPost,
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationTokenRequest = true }
            };

            return RequestHandler.RefreshAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse> RevokeAuthorizationImplAsync(string accessToken, string clientID, string? clientSecret, CancellationToken cancellationToken = default)
        {
            var traktAuthorizationRevokePost = new TraktAuthorizationRevokePost
            {
                Token = accessToken,
                ClientID = clientID,
                ClientSecret = clientSecret
            };

            var request = new AuthorizationRevokeRequest
            {
                TraktAuthorizationRevokePost = traktAuthorizationRevokePost,
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsAuthorizationRevokeRequest = true }
            };

            return RequestHandler.RevokeAuthorizationAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktDevice>> GenerateDeviceImplAsync(string clientID, CancellationToken cancellationToken = default)
        {
            var traktDevicePost = new TraktDevicePost
            {
                ClientID = clientID
            };

            var request = new DeviceRequest
            {
                TraktDevicePost = traktDevicePost,
                Flags = new RequestFlags { IsAuthorizationRequest = true, IsDeviceRequest = true }
            };

            return RequestHandler.GetDeviceAsync(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktAuthorization>> PollForAuthorizationImplAsync(TraktDevice device, string clientID, string? clientSecret, CancellationToken cancellationToken = default)
        {
            var traktAuthorizationPollPost = new TraktAuthorizationPollPost
            {
                Device = device,
                ClientID = clientID,
                ClientSecret = clientSecret
            };

            var request = new AuthorizationPollRequest
            {
                TraktAuthorizationPollPost = traktAuthorizationPollPost,
                Flags = new RequestFlags { IsAuthorizationRequest = true }
            };

            return RequestHandler.PollForAuthorizationAsync(_context, request, device, cancellationToken);
        }
    }
}
