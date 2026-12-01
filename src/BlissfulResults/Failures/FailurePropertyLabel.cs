namespace BlissfulResults;

/// <summary>
///     The default <see cref="IFailureProperty{TSelf,TValue}.Label" /> of a property type, worked out
///     once per type.
/// </summary>
/// <typeparam name="TProperty">The property type.</typeparam>
internal static class FailurePropertyLabel<TProperty>
{
    private const string Suffix = "Property";

    public static readonly string Value = Of(typeof(TProperty).Name);

    private static string Of(string typeName)
        => typeName.Length > Suffix.Length && typeName.EndsWith(Suffix, StringComparison.Ordinal)
            ? typeName[..^Suffix.Length]
            : typeName;
}
