using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>
    /// A Trakt ratings remove post, containing all movies, shows, seasons and / or episodes,
    /// which should be removed from the user's ratings.
    /// </summary>
    public record class TraktSyncRatingsRemovePost
    {
        /// <summary>
        /// An optional list of <see cref="TraktSyncRemovePostMovie" />s.
        /// <para>Each <see cref="TraktSyncRemovePostMovie" /> must have at least a valid Trakt id.</para>
        /// </summary>
        public List<TraktSyncRemovePostMovie>? Movies { get; set; }

        /// <summary>
        /// An optional list of <see cref="TraktSyncRemovePostShow" />s.
        /// <para>Each <see cref="TraktSyncRemovePostShow" /> must have at least a valid Trakt id.</para>
        /// </summary>
        public List<TraktSyncRemovePostShow>? Shows { get; set; }

        /// <summary>
        /// An optional list of <see cref="TraktSyncRemovePostSeason" />s.
        /// <para>Each <see cref="TraktSyncRemovePostSeason" /> must have at least a valid Trakt id.</para>
        /// </summary>
        public List<TraktSyncRemovePostSeason>? Seasons { get; set; }

        /// <summary>
        /// An optional list of <see cref="TraktSyncRemovePostEpisode" />s.
        /// <para>Each <see cref="TraktSyncRemovePostEpisode" /> must have at least a valid Trakt id.</para>
        /// </summary>
        public List<TraktSyncRemovePostEpisode>? Episodes { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public virtual void Validate()
        {
            bool bHasNoMovies = Movies == null || Movies.Count == 0;
            bool bHasNoShows = Shows == null || Shows.Count == 0;
            bool bHasNoSeasons = Seasons == null || Seasons.Count == 0;
            bool bHasNoEpisodes = Episodes == null || Episodes.Count == 0;

            if (bHasNoMovies && bHasNoShows && bHasNoSeasons && bHasNoEpisodes)
                throw new TraktPostValidationException("no ratings items set");
        }
    }
}
