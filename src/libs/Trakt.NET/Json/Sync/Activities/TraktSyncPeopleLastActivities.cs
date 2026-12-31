namespace TraktNET
{
    /// <summary>A collection of UTC datetimes of last activities for people.</summary>
    public record class TraktSyncPeopleLastActivities
    {
        /// <summary>Gets or sets the UTC datetime, when a person was lastly followed or unfollowed.</summary>
        public DateTime? FollowedAt { get; set; }

        /// <summary>Gets or sets the UTC datetime, when a recommended person was lastly hidden or unhidden.</summary>
        public DateTime? HiddenAt { get; set; }
    }
}

