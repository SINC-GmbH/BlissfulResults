using System.Collections;

namespace BlissfulResults;

/// <summary>
///     How a failure stores a property it does not know the value type of: the property itself,
///     read back by its type, its value, and its label for <see cref="Failure.ToString" />.
/// </summary>
/// <remarks>
///     Two slots are equal when their values are. A value that is a sequence (other than a
///     <see cref="string" />) is compared by its elements, in any order but counting duplicates, and
///     rendered as its elements in their order, so a collection-valued property compares and prints
///     by its content rather than by reference and type name.
/// </remarks>
internal sealed record FailurePropertySlot(object Property, object? Value, string Label)
{
    public string? Rendered { get; } = Render(Value);

    public bool Equals(FailurePropertySlot? other)
        => other is not null && ValuesEqual(Value, other.Value);

    public override int GetHashCode()
        => HashOf(Value);

    private static bool ValuesEqual(object? left, object? right)
        => (left, right) switch
        {
            _ when ReferenceEquals(left, right) => true,
            (null, _) or (_, null) => false,
            (string, _) or (_, string) => left.Equals(right),
            (IEnumerable leftItems, IEnumerable rightItems) => SameElements(leftItems, rightItems),
            _ => left.Equals(right)
        };

    // Equal when both hold the same elements equally often, in any order.
    private static bool SameElements(IEnumerable left, IEnumerable right)
    {
        var leftGroups = left
            .Cast<object?>()
            .ToLookup(item => item, ElementComparer.Instance);
        var rightGroups = right
            .Cast<object?>()
            .ToLookup(item => item, ElementComparer.Instance);

        return leftGroups.Count == rightGroups.Count
            && leftGroups.All(group => rightGroups[group.Key].Count() == group.Count());
    }

    private static int HashOf(object? value)
        => value switch
        {
            null => 0,
            string text => text.GetHashCode(),
            // A sum, so the order of the elements does not matter.
            IEnumerable items => items
                .Cast<object?>()
                .Aggregate(17, (hash, item) => unchecked(hash + HashOf(item))),
            _ => value.GetHashCode()
        };

    private static string? Render(object? value)
        => value switch
        {
            null => null,
            string text => text,
            IEnumerable items => $"[{string.Join(", ", items.Cast<object?>().Select(Render))}]",
            _ => value.ToString()
        };

    private sealed class ElementComparer : IEqualityComparer<object?>
    {
        public static ElementComparer Instance { get; } = new();

        public new bool Equals(object? left, object? right)
            => ValuesEqual(left, right);

        public int GetHashCode(object? value)
            => HashOf(value);
    }
}
