using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>A comment post.</summary>
    public record class TraktCommentPost
    {
        /// <summary>Gets or sets the comment's content.</summary>
        public string? Comment { get; set; }

        /// <summary>Gets or sets, whether the comment contains spoiler.</summary>
        public bool? Spoiler { get; set; }

        /// <summary>Gets or sets the GIF to attach to the comment.</summary>
        public TraktCommentGif? Gif { get; set; }

        /// <summary>
        /// Gets or sets the sharing options for the comment post.
        /// See also <seealso cref="TraktConnections" />.
        /// </summary>
        public TraktConnections? Sharing { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public virtual void Validate()
        {
            if (Gif == null || string.IsNullOrWhiteSpace(Gif.Url))
            {
                if (Comment == null)
                    throw new TraktPostValidationException(nameof(Comment), "comment must not be null");

                if (Comment.WordCount() < 5)
                    throw new TraktPostValidationException(nameof(Comment), "comment has too few words - at least five words are required");
            }
        }
    }
}
