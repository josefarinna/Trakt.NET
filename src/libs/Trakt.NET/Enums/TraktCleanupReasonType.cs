namespace TraktNET
{
    /// <summary>Determines the reason a watchlist item could be removed when sorted by cleanup.</summary>
    [TraktEnum]
    public enum TraktCleanupReasonType
    {
        /// <summary>An invalid cleanup reason type.</summary>
        Unspecified,

        /// <summary>The item has been on the list for a long time.</summary>
        Age,

        /// <summary>The item has a low rating.</summary>
        Rating,

        /// <summary>The show has ended or been canceled.</summary>
        Ended,

        /// <summary>The item has a long runtime.</summary>
        Runtime,

        /// <summary>The item does not match the user's taste.</summary>
        Taste
    }
}

