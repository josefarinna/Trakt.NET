using System.Net;

namespace TraktNET
{
    /// <summary>
    /// Provides access to OAuth and device authentication and authorization.
    /// <para>This module contains all methods of the <see href="https://docs.trakt.tv/reference/auth">Trakt API Documentation - Authentication</see> section</para>
    /// </summary>
    public sealed partial class TraktAuthModule
    {
        /// <summary>Gets or sets the Trakt redirect URI for OAuth authentication.</summary>
        public string RedirectUri
        {
            get => _context.RedirectUri;
            set => _context.RedirectUri = value;
        }

        /// <summary>Creates a new OAuth authorization URL. Uses the current <see cref="TraktClient.ClientID" /> and <see cref="RedirectUri" /> to build the authorization URL.</summary>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrl(_context.ClientID, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL. Uses the current <see cref="RedirectUri" /> to build the authorization URL.</summary>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(string clientID, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrl(clientID, RedirectUri, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL.</summary>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="redirectUri">The redirect URI, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(string clientID, string redirectUri, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlCore(clientID, redirectUri, null, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL.</summary>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="redirectUri">The redirect URI, which will be used to build the authorization URL.</param>
        /// <param name="state">
        /// The state variable, which will be used to build the authorization URL. See also <see cref="TraktClient.AntiForgeryToken" />.
        /// This parameter is optional and will not be used if it's null or empty.
        /// </param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrl(string clientID, string redirectUri, string state, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlCore(clientID, redirectUri, state, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL with a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it. Uses the current <see cref="TraktClient.ClientID" /> and <see cref="RedirectUri" />.</summary>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrlWithDefaultState(bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithDefaultState(_context.ClientID, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL with a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it. Uses the current <see cref="RedirectUri" />.</summary>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrlWithDefaultState(string clientID, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithDefaultState(clientID, RedirectUri, showSignupPage, forceLoginPrompt);

        /// <summary>Creates a new OAuth authorization URL with a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it.</summary>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="redirectUri">The redirect URI, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        public string CreateAuthorizationUrlWithDefaultState(string clientID, string redirectUri, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithDefaultStateCore(clientID, redirectUri, showSignupPage, forceLoginPrompt);

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE. Uses the current <see cref="TraktClient.ClientID" /> and <see cref="RedirectUri" /> to build the authorization URL.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />, so that a subsequent call to
        /// <see cref="GetAuthorizationAsync(CancellationToken)" /> automatically exchanges the code using PKCE.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the current client id or redirect URI is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithPkce(TraktPkceChallenge pkce, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithPkce(pkce, _context.ClientID, showSignupPage, forceLoginPrompt);

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE. Uses the current <see cref="RedirectUri" /> to build the authorization URL.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given client id or current redirect URI is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithPkce(TraktPkceChallenge pkce, string clientID, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithPkce(pkce, clientID, RedirectUri, null, showSignupPage, forceLoginPrompt);

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="redirectUri">The redirect URI, which will be used to build the authorization URL.</param>
        /// <param name="state">
        /// The state variable, which will be used to build the authorization URL. See also <see cref="TraktClient.AntiForgeryToken" />.
        /// This parameter is optional and will not be used if it's null.
        /// </param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given client id, redirect URI or state is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithPkce(TraktPkceChallenge pkce, string clientID, string redirectUri,
            string? state = null, bool? showSignupPage = null, bool? forceLoginPrompt = null)
        {
            ArgumentValidator.ThrowIfNull(pkce);
            string url = CreateAuthorizationUrlCore(clientID, redirectUri, state, showSignupPage, forceLoginPrompt, pkce.CodeChallenge, pkce.CodeChallengeMethod);
            _context.CodeVerifier = pkce.CodeVerifier;
            return url;
        }

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE and a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it. Uses the current <see cref="TraktClient.ClientID" /> and <see cref="RedirectUri" />.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the current client id or redirect URI is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithDefaultStateAndPkce(TraktPkceChallenge pkce, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithDefaultStateAndPkce(pkce, _context.ClientID, showSignupPage, forceLoginPrompt);

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE and a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it. Uses the current <see cref="RedirectUri" />.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given client id or current redirect URI is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithDefaultStateAndPkce(TraktPkceChallenge pkce, string clientID, bool? showSignupPage = null, bool? forceLoginPrompt = null)
            => CreateAuthorizationUrlWithDefaultStateAndPkce(pkce, clientID, RedirectUri, showSignupPage, forceLoginPrompt);

        /// <summary>
        /// Creates a new OAuth authorization URL with PKCE and a new <see cref="TraktClient.AntiForgeryToken" /> as state: read it after creating the URL and check that the state of the redirect equals it.
        /// Stores <see cref="TraktPkceChallenge.CodeVerifier" /> in <see cref="TraktClient.CodeVerifier" />.
        /// </summary>
        /// <param name="pkce">The PKCE challenge pair, e.g. created with <see cref="TraktPkce.Create(int)" />.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used to build the authorization URL.</param>
        /// <param name="redirectUri">The redirect URI, which will be used to build the authorization URL.</param>
        /// <param name="showSignupPage">Prefer the account sign up page to be the default.</param>
        /// <param name="forceLoginPrompt">Force the user to sign in and authorize your app.</param>
        /// <returns>The created authorization URL.</returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/getoauthauthorize">
        /// Trakt API Documentation: OAuth: Authorize
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="pkce" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the given client id or redirect URI is invalid, or if the PKCE challenge is invalid.</exception>
        public string CreateAuthorizationUrlWithDefaultStateAndPkce(TraktPkceChallenge pkce, string clientID, string redirectUri,
            bool? showSignupPage = null, bool? forceLoginPrompt = null)
        {
            ArgumentValidator.ThrowIfNull(pkce);
            string url = CreateAuthorizationUrlWithDefaultStateCore(clientID, redirectUri, showSignupPage, forceLoginPrompt, pkce.CodeChallenge, pkce.CodeChallengeMethod);
            _context.CodeVerifier = pkce.CodeVerifier;
            return url;
        }

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token. Uses the current
        /// <see cref="TraktClient.OAuthAuthorizationCode" /> for the request, which has to be set before a call to this method.
        /// Also uses the current <see cref="TraktClient.ClientID" />, <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// If <see cref="TraktClient.CodeVerifier" /> is set, the code is exchanged using PKCE (see <see cref="GetAuthorizationWithPkceAsync(string, string, CancellationToken)" />).
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the OAuth authorization code is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the current OAuth authorization code is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is null, empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(CancellationToken cancellationToken = default)
            => _context.CodeVerifier is string codeVerifier && codeVerifier.Length > 0
                ? GetAuthorizationWithPkceAsync(_context.OAuthAuthorizationCode!, codeVerifier, cancellationToken)
                : GetAuthorizationAsync(_context.OAuthAuthorizationCode!, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token. Uses the current
        /// <see cref="TraktClient.ClientID" />, <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the OAuth authorization code is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given OAuth authorization code is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is null, empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(string code, CancellationToken cancellationToken = default)
            => GetAuthorizationAsync(code, _context.ClientID, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token. Uses the current
        /// <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the OAuth authorization code is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given OAuth authorization code is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the current client secret is null, empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(string code, string clientID, CancellationToken cancellationToken = default)
            => GetAuthorizationImplAsync(code, null, clientID, _context.ClientSecret, RedirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token. Uses the current
        /// <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the OAuth authorization code is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given OAuth authorization code is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is null, empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(string code, string clientID, string clientSecret, CancellationToken cancellationToken = default)
            => GetAuthorizationAsync(code, clientID, clientSecret, RedirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which will be used for the request.</param>
        /// <param name="redirectUri">The redirect URI, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the OAuth authorization code is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given OAuth authorization code is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is null, empty or contains spaces.
        /// Thrown if the given redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationAsync(string code, string clientID, string clientSecret, string redirectUri, CancellationToken cancellationToken = default)
            => GetAuthorizationImplAsync(code, null, clientID, clientSecret, redirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token using PKCE. Uses the current
        /// <see cref="TraktClient.ClientID" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationWithPkceAsync(string code, string codeVerifier, CancellationToken cancellationToken = default)
            => GetAuthorizationWithPkceAsync(code, codeVerifier, _context.ClientID, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token using PKCE. Uses the current
        /// <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationWithPkceAsync(string code, string codeVerifier, string clientID, CancellationToken cancellationToken = default)
            => GetAuthorizationWithPkceAsync(code, codeVerifier, clientID, RedirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token using PKCE.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="redirectUri">The redirect URI, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationWithPkceAsync(string code, string codeVerifier, string clientID, string redirectUri, CancellationToken cancellationToken = default)
            => GetAuthorizationWithPkceAsync(code, codeVerifier, clientID, _context.ClientSecret, redirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the OAuth authorization code from the user for a new access token using PKCE.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="code">The OAuth authorization code, which will be used for the request.</param>
        /// <param name="codeVerifier">The PKCE code verifier, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which is optional when using PKCE.</param>
        /// <param name="redirectUri">The redirect URI, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        public Task<TraktResponse<TraktAuthorization>> GetAuthorizationWithPkceAsync(string code, string codeVerifier, string clientID, string? clientSecret, string redirectUri, CancellationToken cancellationToken = default)
            => GetAuthorizationImplAsync(code, codeVerifier, clientID, clientSecret, redirectUri, cancellationToken);

        /// <summary>
        /// Generates a new Trakt device and starts the device authentication process. Uses the current <see cref="TraktClient.ClientID" /> for the request.
        /// Assigns the returned <see cref="TraktDevice" /> instance to <see cref="TraktClient.Device" /> if successful.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried device.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktDevice" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicecode">
        /// Trakt API Documentation: Devices: Device Code
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown if the current client id is null, empty or contains spaces.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        public Task<TraktResponse<TraktDevice>> GenerateDeviceAsync(CancellationToken cancellationToken = default)
            => GenerateDeviceAsync(_context.ClientID, cancellationToken);

        /// <summary>
        /// Generates a new Trakt device and starts the device authentication process.
        /// Assigns the returned <see cref="TraktDevice" /> instance to <see cref="TraktClient.Device" /> if successful.
        /// </summary>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried device.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktDevice" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicecode">
        /// Trakt API Documentation: Devices: Device Code
        /// </see></para>
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown if the given client id is null, empty or contains spaces.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        public Task<TraktResponse<TraktDevice>> GenerateDeviceAsync(string clientID, CancellationToken cancellationToken = default)
            => GenerateDeviceImplAsync(clientID, cancellationToken);

        /// <summary>
        /// Exchanges the current refresh token for a new access token, without re-authenticating the associated user.
        /// Uses the current <see cref="TraktClient.Authorization" />'s refresh token, <see cref="TraktClient.ClientID" />,
        /// <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the current refresh token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the current refresh token is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the current refresh token is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(_context.Authorization?.RefreshToken!, cancellationToken);

        /// <summary>
        /// Exchanges the current refresh token for a new access token, without re-authenticating the associated user.
        /// Uses the current <see cref="TraktClient.ClientID" />, <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="refreshToken">The refresh token, which will be used for the exchange.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given refresh token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the given refresh token is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given refresh token is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(string refreshToken, CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(refreshToken, _context.ClientID, cancellationToken);

        /// <summary>
        /// Exchanges the current refresh token for a new access token, without re-authenticating the associated user.
        /// Uses the current <see cref="TraktClient.ClientSecret" /> and <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="refreshToken">The refresh token, which will be used for the exchange.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given refresh token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the given refresh token is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given refresh token is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(string refreshToken, string clientID, CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(refreshToken, clientID, _context.ClientSecret, cancellationToken);

        /// <summary>
        /// Exchanges the current refresh token for a new access token, without re-authenticating the associated user.
        /// Uses the current <see cref="RedirectUri" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="refreshToken">The refresh token, which will be used for the exchange.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given refresh token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the given refresh token is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given refresh token is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is empty or contains spaces.
        /// Thrown if the current redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(string refreshToken, string clientID, string? clientSecret, CancellationToken cancellationToken = default)
            => RefreshAuthorizationAsync(refreshToken, clientID, clientSecret, _context.RedirectUri, cancellationToken);

        /// <summary>
        /// Exchanges the current refresh token for a new access token, without re-authenticating the associated user.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="refreshToken">The refresh token, which will be used for the exchange.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which will be used for the request.</param>
        /// <param name="redirectUri">The redirect URI, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthtoken">
        /// Trakt API Documentation: OAuth: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given refresh token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationOAuthException">Thrown if the given refresh token is invalid.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given refresh token is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is empty or contains spaces.
        /// Thrown if the given redirect URI is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> RefreshAuthorizationAsync(string refreshToken, string clientID, string? clientSecret, string redirectUri, CancellationToken cancellationToken = default)
            => RefreshAuthorizationImplAsync(refreshToken, clientID, clientSecret, redirectUri, cancellationToken);

        /// <summary>
        /// Revokes the current access token. If successful, the current access token will be invalid
        /// and the user has to be re-authenticated.
        /// Uses the current <see cref="TraktClient.Authorization" />'s access token, <see cref="TraktClient.ClientID" /> and <see cref="TraktClient.ClientSecret" /> for the request.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse" />
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthrevoke">
        /// Trakt API Documentation: OAuth: Revoke Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the current access token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationException">Thrown if revoking the current access token fails with unknown error.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the current access token is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse> RevokeAuthorizationAsync(CancellationToken cancellationToken = default)
            => RevokeAuthorizationAsync(_context.Authorization?.AccessToken!, cancellationToken);

        /// <summary>
        /// Revokes the current access token. If successful, the current access token will be invalid
        /// and the user has to be re-authenticated.
        /// Uses the current <see cref="TraktClient.ClientID" /> and <see cref="TraktClient.ClientSecret" /> for the request.
        /// </summary>
        /// <param name="accessToken">The given access token, which will be revoked.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse" />
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthrevoke">
        /// Trakt API Documentation: OAuth: Revoke Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given access token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationException">Thrown if revoking the given access token fails with unknown error.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given access token is null, empty or contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse> RevokeAuthorizationAsync(string accessToken, CancellationToken cancellationToken = default)
            => RevokeAuthorizationAsync(accessToken, _context.ClientID, cancellationToken);

        /// <summary>
        /// Revokes the current access token. If successful, the current access token will be invalid
        /// and the user has to be re-authenticated.
        /// Uses the current <see cref="TraktClient.ClientSecret" /> for the request.
        /// </summary>
        /// <param name="accessToken">The given access token, which will be revoked.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse" />
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthrevoke">
        /// Trakt API Documentation: OAuth: Revoke Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given access token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationException">Thrown if revoking the given access token fails with unknown error.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given access token is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// </exception>
        public Task<TraktResponse> RevokeAuthorizationAsync(string accessToken, string clientID, CancellationToken cancellationToken = default)
            => RevokeAuthorizationAsync(accessToken, clientID, _context.ClientSecret, cancellationToken);

        /// <summary>
        /// Revokes the current access token. If successful, the current access token will be invalid
        /// and the user has to be re-authenticated.
        /// </summary>
        /// <param name="accessToken">The given access token, which will be revoked.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">The Trakt Client Secret, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse" />
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthrevoke">
        /// Trakt API Documentation: OAuth: Revoke Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthorizationException">
        /// Thrown if the current <see cref="TraktClient" /> instance is not authorized and the given access token is null,
        /// empty or contains spaces.
        /// </exception>
        /// <exception cref="TraktApiAuthenticationException">Thrown if revoking the given access token fails with unknown error.</exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given access token is null, empty or contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is empty or contains spaces.
        /// </exception>
        public Task<TraktResponse> RevokeAuthorizationAsync(string accessToken, string clientID, string? clientSecret, CancellationToken cancellationToken = default)
            => RevokeAuthorizationImplAsync(accessToken, clientID, clientSecret, cancellationToken);

        /// <summary>
        /// Polls for a new access token. Uses the current <see cref="TraktClient.Device" />, <see cref="TraktClient.ClientID" /> and <see cref="TraktClient.ClientSecret" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicetoken">
        /// Trakt API Documentation: Devices: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationDeviceException">
        /// Thrown if the current device has an invalid device code.
        /// Thrown if the user code of the current device was already approved by the user.
        /// Thrown if the current device code is already expired unused.
        /// Thrown if the user explicitly denied the user code of the current device.
        /// </exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the current device is null, or already expired unused or invalid or its user code contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces (it is optional and may be null).
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> PollForAuthorizationAsync(CancellationToken cancellationToken = default)
            => PollForAuthorizationAsync(_context.Device!, cancellationToken);

        /// <summary>
        /// Polls for a new access token. Uses the current <see cref="TraktClient.ClientID" /> and <see cref="TraktClient.ClientSecret" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="device">The <see cref="TraktDevice" />, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicetoken">
        /// Trakt API Documentation: Devices: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationDeviceException">
        /// Thrown if the given device has an invalid device code.
        /// Thrown if the user code of the given device was already approved by the user.
        /// Thrown if the given device code is already expired unused.
        /// Thrown if the user explicitly denied the user code of the given device.
        /// </exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given device is null, or already expired unused or invalid or its user code contains spaces.
        /// Thrown if the current client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces (it is optional and may be null).
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> PollForAuthorizationAsync(TraktDevice device, CancellationToken cancellationToken = default)
            => PollForAuthorizationAsync(device, _context.ClientID, cancellationToken);

        /// <summary>
        /// Polls for a new access token. Uses the current <see cref="TraktClient.ClientSecret" /> for the request.
        /// Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="device">The <see cref="TraktDevice" />, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicetoken">
        /// Trakt API Documentation: Devices: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationDeviceException">
        /// Thrown if the given device has an invalid device code.
        /// Thrown if the user code of the given device was already approved by the user.
        /// Thrown if the given device code is already expired unused.
        /// Thrown if the user explicitly denied the user code of the given device.
        /// </exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given device is null, or already expired unused or invalid or its user code contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the current client secret is empty or contains spaces (it is optional and may be null).
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> PollForAuthorizationAsync(TraktDevice device, string clientID, CancellationToken cancellationToken = default)
            => PollForAuthorizationImplAsync(device, clientID, _context.ClientSecret, cancellationToken);

        /// <summary>
        /// Polls for a new access token. Assigns the returned <see cref="TraktAuthorization" /> instance to <see cref="TraktClient.Authorization" /> if successful.
        /// </summary>
        /// <param name="device">The <see cref="TraktDevice" />, which will be used for the request.</param>
        /// <param name="clientID">The Trakt Client ID, which will be used for the request.</param>
        /// <param name="clientSecret">
        /// The Trakt Client Secret. Optional: the device token endpoint only requires the device code and client id.
        /// If null, it will not be sent.
        /// </param>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>
        /// A response of type <see cref="TraktResponse{TResponseContentType}" /> containing the queried authorization.
        /// <para>See also <seealso cref="TraktResponse{TResponseContentType}" /> and <seealso cref="TraktAuthorization" />.</para>
        /// </returns>
        /// <remarks>
        /// OAuth authorization is not required.
        /// <para><see href="https://docs.trakt.tv/reference/postoauthdevicetoken">
        /// Trakt API Documentation: Devices: Get Token
        /// </see></para>
        /// </remarks>
        /// <exception cref="TraktApiAuthenticationDeviceException">
        /// Thrown if the given device has an invalid device code.
        /// Thrown if the user code of the given device was already approved by the user.
        /// Thrown if the given device code is already expired unused.
        /// Thrown if the user explicitly denied the user code of the given device.
        /// </exception>
        /// <exception cref="TraktException">Thrown if the request fails.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown if the given device is null, or already expired unused or invalid or its user code contains spaces.
        /// Thrown if the given client id is null, empty or contains spaces.
        /// Thrown if the given client secret is empty or contains spaces (it is optional and may be null).
        /// </exception>
        public Task<TraktResponse<TraktAuthorization>> PollForAuthorizationAsync(TraktDevice device, string clientID, string? clientSecret, CancellationToken cancellationToken = default)
            => PollForAuthorizationImplAsync(device, clientID, clientSecret, cancellationToken);
    }
}
