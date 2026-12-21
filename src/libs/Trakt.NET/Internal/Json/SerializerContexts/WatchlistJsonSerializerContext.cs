#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace TraktNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(TraktWatchlistItem))]
    [JsonSerializable(typeof(IReadOnlyList<TraktWatchlistItem>))]
    [JsonSerializable(typeof(TraktCleanupReason))]
    [JsonSerializable(typeof(IReadOnlyList<TraktCleanupReason>))]
    internal sealed partial class WatchlistJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
