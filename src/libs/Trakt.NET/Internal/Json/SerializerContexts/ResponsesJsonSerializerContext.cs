#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace TraktNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(TraktPostResponseListData))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundEpisode))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundMovie))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundPerson))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundSeason))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundShow))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundShowSeason))]
    [JsonSerializable(typeof(IReadOnlyList<TraktPostResponseNotFoundShowSeason>))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundShowEpisode))]
    [JsonSerializable(typeof(IReadOnlyList<TraktPostResponseNotFoundShowEpisode>))]
    [JsonSerializable(typeof(TraktPostResponseNotFoundUser))]
    internal sealed partial class ResponsesJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
