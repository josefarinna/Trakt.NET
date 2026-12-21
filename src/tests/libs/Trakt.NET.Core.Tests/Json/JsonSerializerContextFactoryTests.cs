#if NET6_0_OR_GREATER
using System.Text.Json.Serialization;

namespace TraktNET.Json
{
    public sealed class JsonSerializerContextFactoryTests
    {
        [Fact]
        public void TestGetContextForRegisteredType()
            => JsonSerializerContextFactory.GetContext<TraktMovie>().GetTypeInfo(typeof(TraktMovie)).ShouldNotBeNull();

        // The context of a list serializes the list itself, not only its items, which many contexts serialize (e.g. uint).
        [Theory]
        [InlineData(typeof(IReadOnlyList<TraktGenre>))]
        [InlineData(typeof(IReadOnlyList<uint>))]
        public void TestGetContextForRegisteredListType(Type type)
            => JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type).ShouldNotBeNull();

        // The types, which only models of a context contain, are serialized by that context too.
        [Theory]
        [InlineData(typeof(TraktConnections))]
        [InlineData(typeof(TraktShowStats))]
        [InlineData(typeof(TraktUserCollectionLimits))]
        [InlineData(typeof(TraktUserNotesLimits))]
        [InlineData(typeof(TraktUserSavedFiltersLimits))]
        [InlineData(typeof(TraktUserSearchLimits))]
        public void TestGetContextForContainedType(Type type)
            => JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type).ShouldNotBeNull();

        [Fact]
        public void TestGetContextReturnsCachedContext()
            => JsonSerializerContextFactory.GetContext<TraktShow>().ShouldBeSameAs(JsonSerializerContextFactory.GetContext<TraktShow>());

        [Fact]
        public void TestGetContextThrowsForUnregisteredType()
            => Should.Throw<NotSupportedException>(() => JsonSerializerContextFactory.GetContext<JsonSerializerContextFactoryTests>())
                .Message.ShouldContain(typeof(JsonSerializerContextFactoryTests).FullName!);

        // The base models (e.g. TraktCheckin) are not serialized themselves, but only through their derived models.
        [Fact]
        public void TestGetContextThrowsForBaseModel()
            => Should.Throw<NotSupportedException>(() => JsonSerializerContextFactory.GetContext<TraktCheckin>());

        // A context, which the factory doesn't know, would never be used.
        [Fact]
        public void TestContextsContainEveryContextOfTheLibrary()
        {
            string[] contextTypes =
            [
                .. typeof(TraktClient).Assembly.GetTypes()
                    .Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            string[] factoryContextTypes =
            [
                .. JsonSerializerContextFactory.Contexts
                    .Select(context => context.GetType().Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            contextTypes.ShouldNotBeEmpty();
            factoryContextTypes.ShouldBe(contextTypes);
        }

        // GetContext is called with the root type of each request body and response: the factory must find every model of
        // the contexts, and in a context, which serializes it.
        [Fact]
        public void TestGetContextFindsEveryModelOfTheContexts()
        {
            Type[] models = [.. GetSerializableTypes()];
            models.ShouldNotBeEmpty();

            string[] modelsNotFound =
            [
                .. models
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.FullName!)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            modelsNotFound.ShouldBeEmpty();
        }

        private static IEnumerable<Type> GetSerializableTypes()
            => typeof(TraktClient).Assembly.GetTypes()
                .Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)))
                .SelectMany(contextType => contextType.GetCustomAttributesData())
                .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
                .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!)
                .Distinct();

        private static bool HasTypeInfoInFactoryContext(Type type)
        {
            try
            {
                return JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type) != null;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }
    }
}
#endif
