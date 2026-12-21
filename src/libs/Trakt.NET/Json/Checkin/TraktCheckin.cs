namespace TraktNET
{
    /// <summary>Base class of the checkin posts. See also <seealso cref="TraktMovieCheckin" /> and <seealso cref="TraktEpisodeCheckin" />.</summary>
    public abstract record class TraktCheckin
    {
        /// <summary>
        /// Gets or sets the sharing options for the checkin post.
        /// See also <seealso cref="TraktConnections" />.
        /// </summary>
        public TraktConnections? Sharing { get; set; }

        /// <summary>Gets or sets the message for the checkin post.</summary>
        public string? Message { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public abstract void Validate();
    }
}
