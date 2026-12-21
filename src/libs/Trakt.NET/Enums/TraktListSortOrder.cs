namespace TraktNET
{
    /// <summary>Determines the sort order for lists of <see cref="TraktList" />.</summary>
    [TraktEnum(HasPathSupport = true)]
    public enum TraktListSortOrder
    {
        /// <summary>An invalid sort order.</summary>
        Unspecified,

        /// <summary>Lists will be sorted by the most popular first.</summary>
        Popular,

        /// <summary>Lists will be sorted by the number of likes first.</summary>
        Likes,

        /// <summary>Lists will be sorted by the number of comments first.</summary>
        Comments,

        /// <summary>Lists will be sorted by the number of items first.</summary>
        Items,

        /// <summary>Lists will be sorted by <see cref="TraktList.CreatedAt" /> first.</summary>
        Added,

        /// <summary>Lists will be sorted by <see cref="TraktList.UpdatedAt" /> first.</summary>
        Updated
    }
}
