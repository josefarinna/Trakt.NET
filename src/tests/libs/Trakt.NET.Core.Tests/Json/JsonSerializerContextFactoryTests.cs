#if NET6_0_OR_GREATER
using System.Text.Json.Serialization;

namespace TraktNET.Json
{
    public sealed class JsonSerializerContextFactoryTests
    {
        [Fact]
        public void TestGetContextForRegisteredType()
            => JsonSerializerContextFactory.GetContext<TraktMovie>().ShouldNotBeNull();

        [Fact]
        public void TestGetContextThrowsForUnregisteredType()
            => Should.Throw<NotSupportedException>(() => JsonSerializerContextFactory.GetContext<JsonSerializerContextFactoryTests>())
                .Message.ShouldContain(typeof(JsonSerializerContextFactoryTests).FullName!);

        // GetContext is called with the root type of each request body and response: the factory must find every model of
        // the contexts, and in a context, which serializes it.
        [Fact]
        public void TestGetContextFindsEveryModelOfTheContexts()
        {
            Type[] models = [.. GetSerializableModelTypes()];
            models.ShouldNotBeEmpty();

            string[] modelsNotFound =
            [
                .. models
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            modelsNotFound.ShouldBeEmpty();
        }

        // A type, which the factory registers for a context, must be in that context too.
        [Fact]
        public void TestGetContextReturnsContextsWhichSerializeTheType()
        {
            Type[] factoryTypes = [.. typeof(TraktClient).Assembly.GetTypes().Where(type => !type.IsGenericTypeDefinition && HasFactoryContext(type))];
            factoryTypes.ShouldNotBeEmpty();

            string[] typesNotInContext =
            [
                .. factoryTypes
                    .Where(type => !HasTypeInfoInFactoryContext(type))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            typesNotInContext.ShouldBeEmpty();
        }

        private static IEnumerable<Type> GetSerializableModelTypes()
            => typeof(TraktClient).Assembly.GetTypes()
                .Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)))
                .SelectMany(contextType => contextType.GetCustomAttributesData())
                .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
                .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!)
                .Where(type => !type.IsGenericType && type != typeof(string))
                .Distinct();

        private static bool HasFactoryContext(Type type)
        {
            try
            {
                JsonSerializerContextFactory.GetContext(type);
                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }

        private static bool HasTypeInfoInFactoryContext(Type type)
            => HasFactoryContext(type) && JsonSerializerContextFactory.GetContext(type).GetTypeInfo(type) != null;
    }
}
#endif
