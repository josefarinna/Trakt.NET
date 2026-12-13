namespace TraktNET
{
    /// <summary>A reason a watchlist item could be removed when sorted by cleanup.</summary>
    public record class TraktCleanupReason
    {
        /// <summary>Gets or sets the cleanup reason type. See also <seealso cref="TraktCleanupReasonType" />.</summary>
        public TraktCleanupReasonType? Type { get; set; }

        /// <summary>Gets or sets the whole number of years on the list (for <see cref="TraktCleanupReasonType.Age" />).</summary>
        public uint? Years { get; set; }

        /// <summary>Gets or sets the rating source, such as <c>"tmdb"</c> (for <see cref="TraktCleanupReasonType.Rating" />).</summary>
        public string? Source { get; set; }

        /// <summary>Gets or sets the rating out of 10 (for <see cref="TraktCleanupReasonType.Rating" />).</summary>
        public float? Rating { get; set; }

        /// <summary>
        /// Gets or sets the show status, such as <see cref="TraktShowStatus.Ended" /> or <see cref="TraktShowStatus.Canceled" />
        /// (for <see cref="TraktCleanupReasonType.Ended" />).
        /// </summary>
        public TraktShowStatus? Status { get; set; }

        /// <summary>Gets or sets the number of seasons (for <see cref="TraktCleanupReasonType.Ended" />).</summary>
        public uint? Seasons { get; set; }

        /// <summary>Gets or sets the runtime in minutes (for <see cref="TraktCleanupReasonType.Runtime" />).</summary>
        public uint? Minutes { get; set; }
    }
}

