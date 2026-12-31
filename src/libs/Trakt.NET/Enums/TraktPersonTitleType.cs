namespace TraktNET
{
    /// <summary>Determines the type of a title associated with a person (movie or show).</summary>
    [TraktEnum]
    public enum TraktPersonTitleType
    {
        /// <summary>An invalid title type.</summary>
        Unspecified,

        /// <summary>The title is a movie.</summary>
        Movie,

        /// <summary>The title is a show.</summary>
        Show
    }
}

