namespace TraktNET
{
    internal abstract class TraktContext
    {
        private string _clientID = string.Empty;
        private string? _clientSecret;
        private string _userAgent = string.Empty;
        private HttpClientProvider? _httpClientProvider;

        internal string ClientID
        {
            get => _clientID;

            set
            {
                ValidateClientID(value);
                _clientID = value;
            }
        }

        internal string? ClientSecret
        {
            get => _clientSecret;

            set
            {
                ValidateClientSecret(value);
                _clientSecret = value;
            }
        }

        internal string RedirectUri { get; set; } = Constants.Api.RedirectUri;

        public string? OAuthAuthorizationCode { get; set; }

        public string? CodeVerifier { get; set; }

        public TraktAuthorization? Authorization { get; set; }

        public TraktDevice? Device { get; set; } = new TraktDevice();

        /// <summary>
        /// Gets the state of the last authorization URL with the default state: 32 cryptographically random bytes, Base64url
        /// encoded. A new one is generated for each URL, so that no state is used for two authorizations.
        /// </summary>
        public string AntiForgeryToken { get; internal set; } = TraktPkce.GenerateCodeVerifier();

        public bool IgnoreOAuthIfOptional { get; set; }

        /// <summary>Provides access to the authentication module. See <seealso cref="TraktAuthModule" />.</summary>
        public TraktAuthModule Auth { get; }

        /// <summary>Provides access to the awards module. See <seealso cref="TraktAwardsModule" />.</summary>
        public TraktAwardsModule Awards { get; }

        /// <summary>Provides access to the calendar module. See <seealso cref="TraktCalendarModule" />.</summary>
        public TraktCalendarModule Calendar { get; }

        /// <summary>Provides access to the certifications module. See <seealso cref="TraktCertificationsModule" />.</summary>
        public TraktCertificationsModule Certifications { get; }

        /// <summary>Provides access to the checkins module. See <seealso cref="TraktCheckinsModule" />.</summary>
        public TraktCheckinsModule Checkins { get; }

        /// <summary>Provides access to the comments module. See <seealso cref="TraktCommentsModule" />.</summary>
        public TraktCommentsModule Comments { get; }

        /// <summary>Provides access to the countries module. See <seealso cref="TraktCountriesModule" />.</summary>
        public TraktCountriesModule Countries { get; }

        /// <summary>Provides access to the episodes module. See <seealso cref="TraktEpisodesModule" />.</summary>
        public TraktEpisodesModule Episodes { get; }

        /// <summary>Provides access to the genres module. See <seealso cref="TraktGenresModule" />.</summary>
        public TraktGenresModule Genres { get; }

        /// <summary>Provides access to the languages module. See <seealso cref="TraktLanguagesModule" />.</summary>
        public TraktLanguagesModule Languages { get; }

        /// <summary>Provides access to the lists module. See <seealso cref="TraktListsModule" />.</summary>
        public TraktListsModule Lists { get; }

        /// <summary>Provides access to the media module. See <seealso cref="TraktMediaModule" />.</summary>
        public TraktMediaModule Media { get; }

        /// <summary>Provides access to the movies module. See <seealso cref="TraktMoviesModule" />.</summary>
        public TraktMoviesModule Movies { get; }

        /// <summary>Provides access to the networks module. See <seealso cref="TraktNetworksModule" />.</summary>
        public TraktNetworksModule Networks { get; }

        /// <summary>Provides access to the notes module. See <seealso cref="TraktNotesModule" />.</summary>
        public TraktNotesModule Notes { get; }

        /// <summary>Provides access to the people module. See <seealso cref="TraktPeopleModule" />.</summary>
        public TraktPeopleModule People { get; }

        /// <summary>Provides access to the recommendations module. See <seealso cref="TraktRecommendationsModule" />.</summary>
        public TraktRecommendationsModule Recommendations { get; }

        /// <summary>Provides access to the scrobble module. See <seealso cref="TraktScrobbleModule" />.</summary>
        public TraktScrobbleModule Scrobble { get; }

        /// <summary>Provides access to the search module. See <seealso cref="TraktSearchModule" />.</summary>
        public TraktSearchModule Search { get; }

        /// <summary>Provides access to the seasons module. See <seealso cref="TraktSeasonsModule" />.</summary>
        public TraktSeasonsModule Seasons { get; }

        /// <summary>Provides access to the shows module. See <seealso cref="TraktShowsModule" />.</summary>
        public TraktShowsModule Shows { get; }

        /// <summary>Provides access to the smart lists module. See <seealso cref="TraktSmartListsModule" />.</summary>
        public TraktSmartListsModule SmartLists { get; }

        /// <summary>Provides access to the sync module. See <seealso cref="TraktSyncModule" />.</summary>
        public TraktSyncModule Sync { get; }

        /// <summary>Provides access to the team module. See <seealso cref="TraktTeamModule" />.</summary>
        public TraktTeamModule Team { get; }

        /// <summary>Provides access to the users module. See <seealso cref="TraktUsersModule" />.</summary>
        public TraktUsersModule Users { get; }

        /// <summary>Provides access to the watchnow module. See <seealso cref="TraktWatchnowModule" />.</summary>
        public TraktWatchnowModule Watchnow { get; }

        /// <summary>Provides access to the Younify module. See <seealso cref="TraktYounifyModule" />.</summary>
        public TraktYounifyModule Younify { get; }

        public static TraktContext Create(string clientID, string? clientSecret = null, string? userAgent = null)
            => new TraktDefaultContext(clientID, clientSecret, userAgent);

        internal Uri BaseUri { get; set; }

        internal Uri BaseAuthorizationUri { get; set; }

        // The default provider is created on first use: AddTraktClient replaces it with the provider of the factory.
        internal HttpClientProvider HttpClientProvider
        {
            get => LazyInitializer.EnsureInitialized(ref _httpClientProvider, static () => new DefaultHttpClientProvider())!;
            set => _httpClientProvider = value;
        }

        internal string UserAgent
        {
            get => _userAgent;

            set
            {
                ValidateUserAgent(value);
                _userAgent = value;
            }
        }

        /// <summary>
        /// Validates the values of a context without creating it, e.g. when a client is registered for dependency injection,
        /// so that an invalid value fails there and not when the first client is resolved.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown, if one of the values is invalid.</exception>
        internal static void Validate(string clientID, string? clientSecret, string? userAgent)
        {
            ValidateClientID(clientID);
            ValidateClientSecret(clientSecret);
            ValidateUserAgent(userAgent ?? Constants.Request.UserAgent);
        }

        private static void ValidateClientID(string clientID)
            => ArgumentValidator.ThrowIfNullOrWhiteSpace(clientID, "client ID must not be null or empty or only whitespace", checkSpaces: true);

        private static void ValidateClientSecret(string? clientSecret)
        {
            if (clientSecret != null)
                ArgumentValidator.ThrowIfNullOrWhiteSpace(clientSecret, "client secret must not be empty or only whitespace", checkSpaces: true);
        }

        // A user agent has spaces between its products and comments (e.g. "MyApp/1.0 (Windows NT 10.0)"), so it is checked
        // with the parser of the User-Agent header, which RequestHandler uses: an invalid value fails here, not in the first request.
        private static void ValidateUserAgent(string userAgent)
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(userAgent, "user agent must not be null or empty or only whitespace");

            using var request = new HttpRequestMessage();

            if (!request.Headers.UserAgent.TryParseAdd(userAgent))
                throw new ArgumentException($"user agent \"{userAgent}\" is not a valid User-Agent header value", nameof(userAgent));
        }

        protected TraktContext(string clientID, string? clientSecret, string? userAgent)
        {
            ClientID = clientID;
            ClientSecret = clientSecret;
            BaseUri = new Uri(Constants.Api.BaseURL);
            BaseAuthorizationUri = new Uri(Constants.Api.BaseAuthorizationURL);
            // Only null uses the default: an empty or invalid value is rejected, like the setter of TraktClient.UserAgent does.
            UserAgent = userAgent ?? Constants.Request.UserAgent;

            Auth = new TraktAuthModule(this);
            Awards = new TraktAwardsModule(this);
            Calendar = new TraktCalendarModule(this);
            Certifications = new TraktCertificationsModule(this);
            Checkins = new TraktCheckinsModule(this);
            Comments = new TraktCommentsModule(this);
            Countries = new TraktCountriesModule(this);
            Episodes = new TraktEpisodesModule(this);
            Genres = new TraktGenresModule(this);
            Languages = new TraktLanguagesModule(this);
            Lists = new TraktListsModule(this);
            Media = new TraktMediaModule(this);
            Movies = new TraktMoviesModule(this);
            Networks = new TraktNetworksModule(this);
            Notes = new TraktNotesModule(this);
            People = new TraktPeopleModule(this);
            Recommendations = new TraktRecommendationsModule(this);
            Scrobble = new TraktScrobbleModule(this);
            Search = new TraktSearchModule(this);
            Seasons = new TraktSeasonsModule(this);
            Shows = new TraktShowsModule(this);
            SmartLists = new TraktSmartListsModule(this);
            Sync = new TraktSyncModule(this);
            Team = new TraktTeamModule(this);
            Users = new TraktUsersModule(this);
            Watchnow = new TraktWatchnowModule(this);
            Younify = new TraktYounifyModule(this);
        }

        internal HttpClient GetHttpClient(bool baseAuthRequest = false) => HttpClientProvider.GetHttpClient(this, baseAuthRequest);
    }
}
