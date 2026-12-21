#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace TraktNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(TraktFilterOperator))]
    [JsonSerializable(typeof(TraktPeopleRole))]
    [JsonSerializable(typeof(TraktSmartList))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartList>))]
    [JsonSerializable(typeof(TraktSmartListImages))]
    [JsonSerializable(typeof(TraktSmartListFilters))]
    [JsonSerializable(typeof(TraktSmartListPost))]
    [JsonSerializable(typeof(TraktSmartListPostResponse))]
    [JsonSerializable(typeof(TraktSmartListDraft))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListDraft>))]
    [JsonSerializable(typeof(TraktSmartListDraftList))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListDraftList>))]
    [JsonSerializable(typeof(TraktSmartListDraftConverted))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListDraftConverted>))]
    [JsonSerializable(typeof(TraktSmartListDraftsSummary))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListDraftsSummary>))]
    [JsonSerializable(typeof(TraktSmartListDraftSummaryList))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListDraftSummaryList>))]
    [JsonSerializable(typeof(TraktListItem))]
    [JsonSerializable(typeof(IReadOnlyList<TraktListItem>))]
    [JsonSerializable(typeof(TraktSmartListTemplate))]
    [JsonSerializable(typeof(IReadOnlyList<TraktSmartListTemplate>))]
    internal sealed partial class SmartListsJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
