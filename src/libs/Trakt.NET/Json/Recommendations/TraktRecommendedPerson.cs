namespace TraktNET
{
    /// <summary>A person recommended to follow.</summary>
    public record class TraktRecommendedPerson
    {
        /// <summary>Gets or sets the recommended person. See also <seealso cref="TraktPerson" />.</summary>
        public TraktPerson? Person { get; set; }

        /// <summary>
        /// Gets or sets the primary role for which the person is recommended.
        /// See also <seealso cref="TraktRecommendedPersonRole" />.
        /// </summary>
        public TraktRecommendedPersonRole? Role { get; set; }

        /// <summary>
        /// Gets or sets how many titles with this person the user has watched.
        /// Zero when <see cref="TraktRecommendedPeople.Source" /> is <see cref="TraktPeopleRecommendationSource.Popular" />.
        /// </summary>
        public uint? WatchedCount { get; set; }

        /// <summary>
        /// Gets or sets up to four watched titles with this person, or popular titles when the recommendation source is popular.
        /// See also <seealso cref="TraktRecommendedPersonTitle" />.
        /// </summary>
        public IReadOnlyList<TraktRecommendedPersonTitle>? Titles { get; set; }
    }
}

