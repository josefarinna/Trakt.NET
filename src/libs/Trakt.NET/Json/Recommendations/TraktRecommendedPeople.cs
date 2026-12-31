namespace TraktNET
{
    /// <summary>A list of people recommended to follow along with how the recommendations were generated.</summary>
    public record class TraktRecommendedPeople
    {
        /// <summary>
        /// Gets or sets the source of the recommendations.
        /// See also <seealso cref="TraktPeopleRecommendationSource" />.
        /// </summary>
        public TraktPeopleRecommendationSource? Source { get; set; }

        /// <summary>
        /// Gets or sets the recommended people.
        /// See also <seealso cref="TraktRecommendedPerson" />.
        /// </summary>
        public IReadOnlyList<TraktRecommendedPerson>? People { get; set; }
    }
}

