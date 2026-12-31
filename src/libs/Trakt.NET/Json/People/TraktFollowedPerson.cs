namespace TraktNET
{
    /// <summary>A person that the user follows.</summary>
    public record class TraktFollowedPerson
    {
        /// <summary>Gets or sets the UTC datetime, when the user started following the person.</summary>
        public DateTime? FollowedAt { get; set; }

        /// <summary>Gets or sets the followed person. See also <seealso cref="TraktPerson" />.</summary>
        public TraktPerson? Person { get; set; }
    }
}

