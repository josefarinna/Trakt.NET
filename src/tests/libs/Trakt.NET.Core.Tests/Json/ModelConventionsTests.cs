using System.Reflection;
using System.Text.Json.Serialization;

namespace TraktNET.Json
{
    public sealed class ModelConventionsTests
    {
#if NET6_0_OR_GREATER
        // The models are records, with equality by value, a readable ToString and with-expressions.
        [Fact]
        public void TestEveryModelOfTheContextsIsARecord()
        {
            Type[] models =
            [
                .. typeof(TraktClient).Assembly.GetTypes()
                    .Where(type => type.IsSubclassOf(typeof(JsonSerializerContext)))
                    .SelectMany(contextType => contextType.GetCustomAttributesData())
                    .Where(attribute => attribute.AttributeType == typeof(JsonSerializableAttribute))
                    .Select(attribute => (Type)attribute.ConstructorArguments[0].Value!)
                    .Where(type => type.IsClass && !type.IsGenericType && type.Assembly == typeof(TraktClient).Assembly)
                    .Distinct()
            ];

            models.ShouldNotBeEmpty();

            string[] modelsWhichAreNotRecords =
            [
                .. models
                    .Where(type => !IsRecord(type))
                    .Select(type => type.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            modelsWhichAreNotRecords.ShouldBeEmpty();
        }

        // The compiler generates the method <Clone>$ only for records.
        private static bool IsRecord(Type type) => type.GetMethod("<Clone>$", BindingFlags.Public | BindingFlags.Instance) != null;
#endif

        // Every enum with generated JSON values must be serialized with them, also by the options used without contexts.
        [Fact]
        public void TestEveryTraktEnumHasItsConverterInTheJsonOptions()
        {
            Type[] enums =
            [
                .. typeof(TraktClient).Assembly.GetTypes()
                    .Where(type => type.IsEnum && type.GetCustomAttribute<TraktEnumAttribute>() != null)
            ];

            enums.ShouldNotBeEmpty();

            string[] enumsWithoutConverter =
            [
                .. enums
                    .Where(enumType => !Constants.Json.JsonOptions.Converters.Any(converter => converter.CanConvert(enumType)))
                    .Select(enumType => enumType.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
            ];

            enumsWithoutConverter.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(TraktCalendarGroup.Day, "\"day\"")]
        [InlineData(TraktSmartListItemType.All, "\"all\"")]
        public void TestEnumIsSerializedWithTheJsonOptions(object value, string expectedJson)
            => System.Text.Json.JsonSerializer.Serialize(value, value.GetType(), TestUtility.CreateConverterOptions([.. Constants.Json.JsonOptions.Converters]))
                .ShouldBe(expectedJson);
    }
}
