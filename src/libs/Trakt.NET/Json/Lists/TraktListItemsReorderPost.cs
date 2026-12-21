namespace TraktNET
{
    /// <summary>A post for reordering the items of a list.</summary>
    public record class TraktListItemsReorderPost
    {
        /// <summary>Gets or sets the IDs of the list items, in their new order.</summary>
        public List<uint>? Rank { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public void Validate()
        {
            if (Rank == null)
                throw new TraktPostValidationException(nameof(Rank), "rank must not be null");
        }
    }
}
