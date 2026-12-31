#if NET6_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace TraktNET
{
    [ExcludeFromCodeCoverage]
    [JsonSerializable(typeof(TraktAnticipatedMediaRecommendation))]
    [JsonSerializable(typeof(IReadOnlyList<TraktAnticipatedMediaRecommendation>))]
    [JsonSerializable(typeof(TraktAnticipatedMovieRecommendation))]
    [JsonSerializable(typeof(IReadOnlyList<TraktAnticipatedMovieRecommendation>))]
    [JsonSerializable(typeof(TraktAnticipatedShowRecommendation))]
    [JsonSerializable(typeof(IReadOnlyList<TraktAnticipatedShowRecommendation>))]
    [JsonSerializable(typeof(TraktFavoritedBy))]
    [JsonSerializable(typeof(IReadOnlyList<TraktFavoritedBy>))]
    [JsonSerializable(typeof(TraktRecommendedMovie))]
    [JsonSerializable(typeof(IReadOnlyList<TraktRecommendedMovie>))]
    [JsonSerializable(typeof(TraktRecommendedPeople))]
    [JsonSerializable(typeof(IReadOnlyList<TraktRecommendedPeople>))]
    [JsonSerializable(typeof(TraktRecommendedPerson))]
    [JsonSerializable(typeof(IReadOnlyList<TraktRecommendedPerson>))]
    [JsonSerializable(typeof(TraktRecommendedPersonTitle))]
    [JsonSerializable(typeof(IReadOnlyList<TraktRecommendedPersonTitle>))]
    [JsonSerializable(typeof(TraktRecommendedShow))]
    [JsonSerializable(typeof(IReadOnlyList<TraktRecommendedShow>))]
    internal sealed partial class RecommendationsJsonSerializerContext : JsonSerializerContext
    {
    }
}
#endif
