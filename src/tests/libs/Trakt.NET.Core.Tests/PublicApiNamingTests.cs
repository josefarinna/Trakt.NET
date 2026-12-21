using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace TraktNET
{
    public sealed class PublicApiNamingTests
    {
        // Acronyms are written in uppercase (ID, IDs, VIP), as described in AGENTS.md: a word "Id", "Ids" or "Vip" is followed by
        // an uppercase letter, a digit or the end of the name (e.g. "ClientId", "listIds", "TraktVipVeteranTitle").
        private static readonly Regex s_lowercaseAcronym = new("(Id|Ids|Vip)(?=[A-Z0-9_]|$)", RegexOptions.CultureInvariant);

        private const BindingFlags DeclaredMembers = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            | BindingFlags.Static | BindingFlags.DeclaredOnly;

        [Fact]
        public void TestPublicNamesWriteAcronymsInUppercase()
        {
            string[] names = [.. GetPublicNames().Where(name => s_lowercaseAcronym.IsMatch(name)).Distinct().OrderBy(name => name, StringComparer.Ordinal)];
            names.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("ClientId", true)]
        [InlineData("listIds", true)]
        [InlineData("traktListId", true)]
        [InlineData("TraktVipVeteranTitle", true)]
        [InlineData("Vip", true)]
        [InlineData("ClientID", false)]
        [InlineData("listIDs", false)]
        [InlineData("IsValid", false)]
        [InlineData("Identifier", false)]
        [InlineData("Video", false)]
        public void TestLowercaseAcronymPattern(string name, bool expected)
            => s_lowercaseAcronym.IsMatch(name).ShouldBe(expected);

        private static IEnumerable<string> GetPublicNames()
        {
            IEnumerable<Type> types = typeof(TraktClient).Assembly.GetExportedTypes().Where(type => !IsCompilerGenerated(type));

            foreach (Type type in types)
            {
                yield return $"{type.Name}";

                foreach (MemberInfo member in type.GetMembers(DeclaredMembers).Where(IsVisible).Where(member => !IsCompilerGenerated(member)))
                {
                    yield return $"{type.Name}.{member.Name}";

                    if (member is MethodBase method)
                    {
                        foreach (ParameterInfo parameter in method.GetParameters())
                            yield return $"{type.Name}.{member.Name}({parameter.Name})";
                    }
                }
            }
        }

        private static bool IsVisible(MemberInfo member)
            => member switch
            {
                MethodBase method => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly,
                FieldInfo field => field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly,
                PropertyInfo property => property.GetAccessors(nonPublic: true).Any(accessor => accessor.IsPublic || accessor.IsFamily || accessor.IsFamilyOrAssembly),
                EventInfo eventInfo => eventInfo.AddMethod is { } add && (add.IsPublic || add.IsFamily || add.IsFamilyOrAssembly),
                Type nestedType => nestedType.IsNestedPublic || nestedType.IsNestedFamily || nestedType.IsNestedFamORAssem,
                _ => false
            };

        // The members, which the compiler generates (e.g. <Clone>$ and EqualityContract of the records), are not named in the code.
        private static bool IsCompilerGenerated(MemberInfo member)
            => member.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) || member.Name.Contains('<');
    }
}
