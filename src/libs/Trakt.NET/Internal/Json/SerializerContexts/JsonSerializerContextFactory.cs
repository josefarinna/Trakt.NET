#if NET6_0_OR_GREATER
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>
    /// Finds the source generated <see cref="JsonSerializerContext" />, which serializes a type.
    /// <para>
    /// The contexts are asked for the type with <see cref="JsonSerializerContext.GetTypeInfo(Type)" />, which returns its metadata
    /// for the types registered with <c>[JsonSerializable]</c> and the types they contain, so a model only needs to be registered
    /// in its context. The context found for each type is cached.
    /// </para>
    /// </summary>
    internal static class JsonSerializerContextFactory
    {
        // NOTE: JsonSerializerOptions needs to be copied, because the constructor
        //       of JsonSerializerContext makes JsonSerializerOptions readonly,
        //       which results in InvalidOperationException on multiple calls.
        //       Therefore each JsonSerializerContext gets it's own copied JsonSerializerOptions instance.
        private static readonly JsonSerializerContext[] s_jsonSerializerContexts =
        [
            new AwardsJsonSerializerContext(CreateOptions()),
            new AuthenticationJsonSerializerContext(CreateOptions()),
            new CalendarsJsonSerializerContext(CreateOptions()),
            new CertificationsJsonSerializerContext(CreateOptions()),
            new CheckinJsonSerializerContext(CreateOptions()),
            new CommentsJsonSerializerContext(CreateOptions()),
            new CountriesJsonSerializerContext(CreateOptions()),
            new EpisodesJsonSerializerContext(CreateOptions()),
            new GeneralJsonSerializerContext(CreateOptions()),
            new GenresJsonSerializerContext(CreateOptions()),
            new HistoryJsonSerializerContext(CreateOptions()),
            new LanguagesJsonSerializerContext(CreateOptions()),
            new ListsJsonSerializerContext(CreateOptions()),
            new MediaJsonSerializerContext(CreateOptions()),
            new MoviesJsonSerializerContext(CreateOptions()),
            new NetworksJsonSerializerContext(CreateOptions()),
            new NotesJsonSerializerContext(CreateOptions()),
            new PeopleJsonSerializerContext(CreateOptions()),
            new RatingsJsonSerializerContext(CreateOptions()),
            new RecommendationsJsonSerializerContext(CreateOptions()),
            new ResponsesJsonSerializerContext(CreateOptions()),
            new ScrobblesJsonSerializerContext(CreateOptions()),
            new SearchsJsonSerializerContext(CreateOptions()),
            new SeasonsJsonSerializerContext(CreateOptions()),
            new ShowsJsonSerializerContext(CreateOptions()),
            new SmartListsJsonSerializerContext(CreateOptions()),
            new SyncsJsonSerializerContext(CreateOptions()),
            new TeamJsonSerializerContext(CreateOptions()),
            new UsersJsonSerializerContext(CreateOptions()),
            new WatchedJsonSerializerContext(CreateOptions()),
            new WatchlistJsonSerializerContext(CreateOptions()),
            new WatchnowJsonSerializerContext(CreateOptions()),
            new YounifyJsonSerializerContext(CreateOptions())
        ];

        private static readonly ConcurrentDictionary<Type, JsonSerializerContext> s_contextsByType = new();

        /// <summary>The contexts, which serialize the models of the library.</summary>
        internal static IReadOnlyList<JsonSerializerContext> Contexts => s_jsonSerializerContexts;

        internal static JsonSerializerContext GetContext<TJsonObjectType>() => GetContext(typeof(TJsonObjectType));

        internal static JsonSerializerContext GetContext(Type jsonObjectType)
        {
            if (s_contextsByType.TryGetValue(jsonObjectType, out JsonSerializerContext? context))
                return context;

            // A type, which no context serializes, is not cached: it is an error of the library, not a type requested again.
            context = FindContext(jsonObjectType)
                ?? throw new NotSupportedException($"Json type {jsonObjectType.FullName} has no registered json serializer context.");

            return s_contextsByType.GetOrAdd(jsonObjectType, context);
        }

        private static JsonSerializerContext? FindContext(Type jsonObjectType)
        {
            foreach (JsonSerializerContext context in s_jsonSerializerContexts)
            {
                if (context.GetTypeInfo(jsonObjectType) != null)
                    return context;
            }

            return null;
        }

        private static JsonSerializerOptions CreateOptions() => new(Constants.Json.JsonOptions);
    }
}
#endif
