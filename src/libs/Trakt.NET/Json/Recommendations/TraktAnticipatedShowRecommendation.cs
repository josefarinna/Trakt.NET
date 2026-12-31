namespace TraktNET
{
    /// <summary>An anticipated Trakt show recommendation.</summary>
    public record class TraktAnticipatedShowRecommendation
    {
        /// <summary>The show. See also <seealso cref="TraktShow" />.</summary>
        public TraktShow? Show { get; set; }

        /// <summary>The recommendation score for the show.</summary>
        public float? Score { get; set; }

#if NET7_0_OR_GREATER
        /// <summary>The release date of the show.</summary>
        public DateOnly? Released { get; set; }
#else
        /// <summary>The UTC datetime when the show was released.</summary>
        public DateTime? Released { get; set; }
#endif

        /// <summary>
        /// Gets or sets the people the user follows who worked on the show, with their roles.
        /// Empty when nobody the user follows worked on it.
        /// See also <seealso cref="TraktFollowedPersonTitleCredit" />.
        /// </summary>
        public IReadOnlyList<TraktFollowedPersonTitleCredit>? FollowedPeople { get; set; }

        /// <summary>Gets a string representation of the show recommendation.</summary>
        /// <returns>A string representation of the show recommendation.</returns>
        public override string ToString()
        {
            if (Show != null)
            {
                return Show.ToString();
            }

            return string.Empty;
        }
    }
}
