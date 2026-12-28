using System.Reflection;
using System.Runtime.CompilerServices;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     Finds and names the extension methods of the library, for the tests that check whether each
///     overload is covered.
/// </summary>
internal static class Overloads
{
    /// <summary>Every public extension method of the library.</summary>
    internal static IEnumerable<MethodInfo> All()
        => typeof(Result).Assembly
            .GetExportedTypes()
            .Where(type => type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.IsDefined(typeof(ExtensionAttribute)));

    // Identifies a method across generic instantiations: Map<string, int> is Map<TInput, TTarget>.
    internal static (Module, int) GetIdentity(MethodInfo method)
        => (method.Module, method.MetadataToken);

    // E.g. "Map(Task<Result<TInput>>, Func<TInput,TTarget>)", for the test names and messages.
    internal static string GetSignature(MethodInfo method)
    {
        var definition = method.IsGenericMethod
            ? method.GetGenericMethodDefinition()
            : method;
        var parameters = definition
            .GetParameters()
            .Select(parameter => TypeName(parameter.ParameterType));
        return $"{definition.DeclaringType!.Name.Split('`')[0]}.{definition.Name}({string.Join(", ", parameters)})";
    }

    private static string TypeName(Type type)
    {
        if (!type.IsGenericType)
        {
            return type.Name;
        }

        var arguments = type
            .GetGenericArguments()
            .Select(TypeName);
        return $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(",", arguments)}>";
    }
}
