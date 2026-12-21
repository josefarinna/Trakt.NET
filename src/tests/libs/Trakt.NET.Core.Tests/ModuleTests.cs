using System.Reflection;

namespace TraktNET
{
    public sealed class ModuleTests
    {
        // The modules are created by the context only: their constructor is internal and takes the context, which is internal too.
        public static TheoryData<Type> ModuleTypes
        {
            get
            {
                var data = new TheoryData<Type>();

                foreach (Type type in typeof(TraktClient).Assembly.GetExportedTypes()
                    .Where(type => type.Name.StartsWith("Trakt", StringComparison.Ordinal) && type.Name.EndsWith("Module", StringComparison.Ordinal))
                    .OrderBy(type => type.Name, StringComparer.Ordinal))
                {
                    data.Add(type);
                }

                return data;
            }
        }

        [Fact]
        public void TestModuleTypesAreFound()
            => ModuleTypes.Count.ShouldBe(typeof(TraktContext).GetProperties().Count(property => property.PropertyType.Name.EndsWith("Module", StringComparison.Ordinal)));

        [Theory]
        [MemberData(nameof(ModuleTypes))]
        public void TestModuleHasOnlyAnInternalConstructorWithContext(Type moduleType)
        {
            moduleType.GetConstructors().ShouldBeEmpty();

            ConstructorInfo constructor = moduleType.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).ShouldHaveSingleItem();
            constructor.IsAssembly.ShouldBeTrue();
            constructor.GetParameters().ShouldHaveSingleItem().ParameterType.ShouldBe(typeof(TraktContext));
        }

        [Theory]
        [MemberData(nameof(ModuleTypes))]
        public void TestModuleConstructorThrowsArgumentExceptionWithoutContext(Type moduleType)
        {
            ConstructorInfo constructor = moduleType.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).ShouldHaveSingleItem();

            TargetInvocationException exception = Should.Throw<TargetInvocationException>(() => constructor.Invoke([null]));
            exception.InnerException.ShouldBeOfType<ArgumentNullException>();
        }

        [Theory]
        [MemberData(nameof(ModuleTypes))]
        public void TestModuleIsCreatedWithContext(Type moduleType)
        {
            var context = TraktContext.Create(TestConstants.ClientID);
            PropertyInfo property = typeof(TraktContext).GetProperties().Single(property => property.PropertyType == moduleType);

            object? module = property.GetValue(context);

            module.ShouldNotBeNull();
            module.ShouldBeOfType(moduleType);
        }
    }
}
