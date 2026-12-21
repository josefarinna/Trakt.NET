namespace TraktNET
{
    /// <summary>A checkin for a Trakt episode.</summary>
    public record class TraktEpisodeCheckin : TraktCheckin
    {
#if NET5_0 || NET6_0 || NET7_0
        /// <summary>Initializes a new <see cref="TraktEpisodeCheckin" />.</summary>
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public TraktEpisodeCheckin() => Episode = default!;
#endif

        /// <summary>
        /// Gets or sets the required Trakt episode for the checkin.
        /// See also <seealso cref="TraktEpisode" />.
        /// </summary>
        public required TraktEpisode Episode { get; set; }

        /// <summary>
        /// Gets or sets the Trakt show for the checkin.
        /// See also <seealso cref="TraktShow" />.
        /// </summary>
        public TraktShow? Show { get; set; }

        /// <summary>
        /// Validates the checkin. The episode must be identified either by its IDs or,
        /// as the Trakt API also accepts, by the show IDs and the episode's season and number.
        /// </summary>
        public override void Validate()
        {
            ArgumentValidator.ThrowIfNull(Episode);

            bool hasEpisodeIDs = Episode.IDs is { HasAnyID: true };
            bool hasShowSeasonAndNumber = Show?.IDs is { HasAnyID: true } && Episode.Season.HasValue && Episode.Number.HasValue;

            if (!hasEpisodeIDs && !hasShowSeasonAndNumber)
            {
                throw new TraktPostValidationException(nameof(Episode),
                    $"{nameof(Episode)} has not any IDs set, nor a {nameof(Show)} with IDs and the episode's season and number");
            }
        }
    }
}
