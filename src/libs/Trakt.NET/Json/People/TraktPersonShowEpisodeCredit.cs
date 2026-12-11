namespace TraktNET
{
    /// <summary>Contains a person's cast and crew credits for a single episode of a show.</summary>
    public record class TraktPersonShowEpisodeCredit
    {
        /// <summary>
        /// Gets or sets the acting roles for this episode.
        /// Empty when the person only has crew jobs on the episode.
        /// </summary>
        public List<string>? Characters { get; set; }

        /// <summary>
        /// Gets or sets the crew jobs grouped by department (e.g. <c>"production"</c>, <c>"directing"</c>).
        /// Empty when the person only acted on the episode.
        /// </summary>
        public Dictionary<string, List<string>>? Jobs { get; set; }

        /// <summary>Gets or sets the episode. See also <seealso cref="TraktEpisode" />.</summary>
        public TraktEpisode? Episode { get; set; }
    }
}
