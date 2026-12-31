namespace TraktNET
{
    /// <summary>A followed person and their roles on an upcoming title.</summary>
    public record class TraktFollowedPersonTitleCredit
    {
        /// <summary>Gets or sets the followed person. See also <seealso cref="TraktPerson" />.</summary>
        public TraktPerson? Person { get; set; }

        /// <summary>
        /// Gets or sets the roles the person has on the title.
        /// See also <seealso cref="TraktFollowedPersonRole" />.
        /// </summary>
        public IReadOnlyList<TraktFollowedPersonRole>? Roles { get; set; }
    }
}

