namespace TraktNET
{
    /// <summary>A movie or show associated with a recommended person.</summary>
    public record class TraktRecommendedPersonTitle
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
    }
}

