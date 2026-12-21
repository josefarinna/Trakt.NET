namespace TraktNET
{
    /// <summary>
    /// Provides access to all functionality of this library.
    /// <para>Provides the only access to all of the library's modules.</para>
    /// </summary>
    public sealed partial class TraktClient
    {
        /// <summary>Gets or sets the Trakt Client ID. See also <seealso cref="ClientSecret" />.</summary>
        public string ClientID
        {
            get => _context.ClientID;
            set => _context.ClientID = value;
        }

        /// <summary>Gets or sets the Trakt Client Secret. See also <seealso cref="ClientID" />.</summary>
        public string? ClientSecret
        {
            get => _context.ClientSecret;
            set => _context.ClientSecret = value;
        }

        /// <summary>Gets or sets the PKCE code verifier.</summary>
        public string? CodeVerifier
        {
            get => _context.CodeVerifier;
            set => _context.CodeVerifier = value;
        }

        /// <summary>Gets or sets the Trakt Authorization information. See also <seealso cref="TraktAuthorization" />.</summary>
        public TraktAuthorization? Authorization
        {
            get => _context.Authorization;
            set => _context.Authorization = value;
        }

        /// <summary>Gets or sets the OAuth authorization code.</summary>
        public string? OAuthAuthorizationCode
        {
            get => _context.OAuthAuthorizationCode;
            set => _context.OAuthAuthorizationCode = value;
        }

        /// <summary>Gets or sets the Trakt Device information for Device authentication. See also <seealso cref="TraktDevice" />.</summary>
        public TraktDevice? Device
        {
            get => _context.Device;
            set => _context.Device = value;
        }

        /// <summary>
        /// Gets the state of the last authorization URL created with the default state (e.g.
        /// <see cref="TraktAuthModule.CreateAuthorizationUrlWithDefaultState(bool?, bool?)" />): 32 cryptographically random bytes,
        /// Base64url encoded. A new one is generated for each URL: check that the state of the redirect equals it.
        /// </summary>
        public string AntiForgeryToken => _context.AntiForgeryToken;

        /// <summary>Gets or sets, whether authorization should be ignored, if it is optional. This is disabled by default.</summary>
        public bool IgnoreOAuthIfOptional
        {
            get => _context.IgnoreOAuthIfOptional;
            set => _context.IgnoreOAuthIfOptional = value;
        }

        /// <summary>
        /// Gets or sets the User Agent that will be used in all API requests, e.g. "MyApp/1.0 (Windows NT 10.0)".
        /// </summary>
        /// <exception cref="ArgumentException">Thrown, if the value is null, empty, whitespace or not a valid User-Agent header value.</exception>
        public string UserAgent
        {
            get => _context.UserAgent;
            set => _context.UserAgent = value;
        }

        /// <summary>Provides access to the authentication module. See <seealso cref="TraktAuthModule" />.</summary>
        public TraktAuthModule Auth => _context.Auth;

        /// <summary>Provides access to the awards module. See <seealso cref="TraktAwardsModule" />.</summary>
        public TraktAwardsModule Awards => _context.Awards;

        /// <summary>Provides access to the calendar module. See <seealso cref="TraktCalendarModule" />.</summary>
        public TraktCalendarModule Calendar => _context.Calendar;

        /// <summary>Provides access to the certifications module. See <seealso cref="TraktCertificationsModule" />.</summary>
        public TraktCertificationsModule Certifications => _context.Certifications;

        /// <summary>Provides access to the checkins module. See <seealso cref="TraktCheckinsModule" />.</summary>
        public TraktCheckinsModule Checkins => _context.Checkins;

        /// <summary>Provides access to the comments module. See <seealso cref="TraktCommentsModule" />.</summary>
        public TraktCommentsModule Comments => _context.Comments;

        /// <summary>Provides access to the countries module. See <seealso cref="TraktCountriesModule" />.</summary>
        public TraktCountriesModule Countries => _context.Countries;

        /// <summary>Provides access to the episodes module. See <seealso cref="TraktEpisodesModule" />.</summary>
        public TraktEpisodesModule Episodes => _context.Episodes;

        /// <summary>Provides access to the genres module. See <seealso cref="TraktGenresModule" />.</summary>
        public TraktGenresModule Genres => _context.Genres;

        /// <summary>Provides access to the languages module. See <seealso cref="TraktLanguagesModule" />.</summary>
        public TraktLanguagesModule Languages => _context.Languages;

        /// <summary>Provides access to the lists module. See <seealso cref="TraktListsModule" />.</summary>
        public TraktListsModule Lists => _context.Lists;

        /// <summary>Provides access to the media module. See <seealso cref="TraktMediaModule" />.</summary>
        public TraktMediaModule Media => _context.Media;

        /// <summary>Provides access to the movies module. See <seealso cref="TraktMoviesModule" />.</summary>
        public TraktMoviesModule Movies => _context.Movies;

        /// <summary>Provides access to the networks module. See <seealso cref="TraktNetworksModule" />.</summary>
        public TraktNetworksModule Networks => _context.Networks;

        /// <summary>Provides access to the notes module. See <seealso cref="TraktNotesModule" />.</summary>
        public TraktNotesModule Notes => _context.Notes;

        /// <summary>Provides access to the people module. See <seealso cref="TraktPeopleModule" />.</summary>
        public TraktPeopleModule People => _context.People;

        /// <summary>Provides access to the recommendations module. See <seealso cref="TraktRecommendationsModule" />.</summary>
        public TraktRecommendationsModule Recommendations => _context.Recommendations;

        /// <summary>Provides access to the scrobble module. See <seealso cref="TraktScrobbleModule" />.</summary>
        public TraktScrobbleModule Scrobble => _context.Scrobble;

        /// <summary>Provides access to the search module. See <seealso cref="TraktSearchModule" />.</summary>
        public TraktSearchModule Search => _context.Search;

        /// <summary>Provides access to the seasons module. See <seealso cref="TraktSeasonsModule" />.</summary>
        public TraktSeasonsModule Seasons => _context.Seasons;

        /// <summary>Provides access to the shows module. See <seealso cref="TraktShowsModule" />.</summary>
        public TraktShowsModule Shows => _context.Shows;

        /// <summary>Provides access to the sync module. See <seealso cref="TraktSyncModule" />.</summary>
        public TraktSyncModule Sync => _context.Sync;

        /// <summary>Provides access to the team module. See <seealso cref="TraktTeamModule" />.</summary>
        public TraktTeamModule Team => _context.Team;

        /// <summary>Provides access to the users module. See <seealso cref="TraktUsersModule" />.</summary>
        public TraktUsersModule Users => _context.Users;

        /// <summary>Provides access to the smart lists module. See <seealso cref="TraktSmartListsModule" />.</summary>
        public TraktSmartListsModule SmartLists => _context.SmartLists;

        /// <summary>Provides access to the watchnow module. See <seealso cref="TraktWatchnowModule" />.</summary>
        public TraktWatchnowModule Watchnow => _context.Watchnow;

        /// <summary>Provides access to the Younify module. See <seealso cref="TraktYounifyModule" />.</summary>
        public TraktYounifyModule Younify => _context.Younify;

        /// <summary>
        /// Creates a <see cref="TraktClient" /> with the given <paramref name="clientID" />, <paramref name="clientSecret" /> and <paramref name="userAgent" />.
        /// </summary>
        /// <param name="clientID">The Trakt Client ID to be used in the <see cref="TraktClient" />.</param>
        /// <param name="clientSecret">The optional Trakt Client Secret to be used in the <see cref="TraktClient" />.</param>
        /// <param name="userAgent">The optional User Agent to be used in the <see cref="TraktClient" />.</param>
        /// <returns>A <see cref="TraktClient" /> instance.</returns>
        /// <exception cref="ArgumentException">Thrown, if one of the given values is not valid.</exception>
        public static TraktClient Create(string clientID, string? clientSecret = null, string? userAgent = null) => new(new TraktDefaultContext(clientID, clientSecret, userAgent));

        /// <summary>Initializes a new instance of the <see cref="TraktClient" /> class.</summary>
        /// <param name="clientID">The Trakt Client ID. See <seealso cref="ClientID" />.</param>
        /// <param name="clientSecret">The Trakt Client Secret. See <seealso cref="ClientSecret" />.</param>
        /// <param name="userAgent">The User Agent that will be used in all API requests.</param>
        public TraktClient(string clientID, string? clientSecret = null, string? userAgent = null)
            : this(new TraktDefaultContext(clientID, clientSecret, userAgent))
        {
        }
    }
}
