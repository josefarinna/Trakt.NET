using System.ComponentModel;

namespace System.Runtime.CompilerServices
{
    // Fix for error "CS0518 Predefined type 'System.Runtime.CompilerServices.IsExternalInit' is not defined or imported"
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal sealed class IsExternalInit { }

#if !NET7_0_OR_GREATER
    // The polyfills are internal: public ones would be part of the API of the library and conflict with the types of the
    // runtime and of other libraries in the applications. .NET 7 and later have them.

    // Fix for error "CS0656 Missing compiler required member 'System.Runtime.CompilerServices.RequiredMemberAttribute..ctor'"
    [AttributeUsage(AttributeTargets.All)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal sealed class RequiredMemberAttribute : Attribute { }

    // Fix for error "CS0656 Missing compiler required member 'System.Runtime.CompilerServices.CompilerFeatureRequiredAttribute..ctor'"
    [AttributeUsage(AttributeTargets.All)]
    [EditorBrowsable(EditorBrowsableState.Never)]
#pragma warning disable CS9113 // Parameter is unread.
    internal sealed class CompilerFeatureRequiredAttribute(string name) : Attribute { }
#pragma warning restore CS9113 // Parameter is unread.
#endif
}

#if TRAKT_NETSTANDARD_TARGET || NET5_0 || NET6_0
namespace System.Diagnostics.CodeAnalysis
{
    // Fix for error "CS0656 Missing compiler required member 'System.Diagnostics.CodeAnalysis.SetsRequiredMemberAttribute..ctor'"
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    internal sealed class SetsRequiredMembersAttribute : Attribute { }
}
#endif
