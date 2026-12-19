using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>A post for updating the notes of a list, favorites or watchlist item.</summary>
    public record class TraktListItemUpdatePost
    {
        /// <summary>
        /// Gets or sets the item's notes. Null deletes the current notes, so it is always sent, also when null.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public string? Notes { get; set; }
    }
}
