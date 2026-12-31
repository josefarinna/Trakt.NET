namespace TraktNET
{
    /// <summary>An upcoming movie or show with the followed people credited on it.</summary>
    public record class TraktFollowedPersonTitle
    {
        /// <summary>Gets or sets the type of the title. See also <seealso cref="TraktPersonTitleType" />.</summary>
        public TraktPersonTitleType? Type { get; set; }

        /// <summary>
        /// Gets or sets the movie, if <see cref="Type" /> is <see cref="TraktPersonTitleType.Movie" />.
        /// See also <seealso cref="TraktMovie" />.
        /// </summary>
        public TraktMovie? Movie { get; set; }

        /// <summary>
        /// Gets or sets the show, if <see cref="Type" /> is <see cref="TraktPersonTitleType.Show" />.
        /// See also <seealso cref="TraktShow" />.
        /// </summary>
        public TraktShow? Show { get; set; }

        /// <summary>
        /// Gets or sets the followed people credited on this title and their roles.
        /// See also <seealso cref="TraktFollowedPersonTitleCredit" />.
        /// </summary>
        public IReadOnlyList<TraktFollowedPersonTitleCredit>? People { get; set; }
    }
}

