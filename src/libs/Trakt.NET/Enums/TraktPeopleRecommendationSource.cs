namespace TraktNET
{
    /// <summary>Determines how the list of recommended people was generated.</summary>
    [TraktEnum]
    public enum TraktPeopleRecommendationSource
    {
        /// <summary>An invalid recommendation source.</summary>
        Unspecified,

        /// <summary>Based on what the user has watched.</summary>
        Taste,

        /// <summary>Fallback to popular people when there is too little watch history.</summary>
        Popular
    }
}

