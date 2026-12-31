namespace TraktNET
{
    /// <summary>Determines the role a followed person has on an upcoming title.</summary>
    [TraktEnum]
    public enum TraktFollowedPersonRole
    {
        /// <summary>An invalid role.</summary>
        Unspecified,

        /// <summary>The person acts in the title.</summary>
        Acting,

        /// <summary>The person directs the title.</summary>
        Directing,

        /// <summary>The person writes the title.</summary>
        Writing,

        /// <summary>The person created the title.</summary>
        Creating
    }
}

