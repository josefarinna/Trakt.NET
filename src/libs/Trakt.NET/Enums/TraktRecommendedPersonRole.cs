namespace TraktNET
{
    /// <summary>Determines the primary role of a recommended person.</summary>
    [TraktEnum]
    public enum TraktRecommendedPersonRole
    {
        /// <summary>An invalid role.</summary>
        Unspecified,

        /// <summary>The person is recommended for acting.</summary>
        Acting,

        /// <summary>The person is recommended for directing.</summary>
        Directing,

        /// <summary>The person is recommended for writing or creating.</summary>
        Making
    }
}

