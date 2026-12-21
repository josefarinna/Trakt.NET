namespace TraktNET
{
    /// <summary>Base class of the scrobble posts. See also <seealso cref="TraktMovieScrobblePost" /> and <seealso cref="TraktEpisodeScrobblePost" />.</summary>
    public record class TraktScrobblePost
    {
#if NET5_0 || NET6_0 || NET7_0
        /// <summary>Initializes a new <see cref="TraktScrobblePost" />.</summary>
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public TraktScrobblePost()
        {
        }
#endif

        /// <summary>Gets or sets the required progress. Should be a value between 0 and 100.</summary>
        public required float Progress { get; set; }

        /// <summary>Gets or sets the app version for the scrobble post.</summary>
        public string? AppVersion { get; set; }

        /// <summary>Gets or sets the app build date for the scrobble post.</summary>
        public string? AppDate { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public virtual void Validate()
        {
            if (Progress.CompareTo(0.0f) < 0 || Progress.CompareTo(100.0f) > 0)
                throw new TraktPostValidationException(nameof(Progress), "progress value not valid - value must be between 0 and 100");
        }
    }
}
