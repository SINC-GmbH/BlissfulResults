namespace BlissfulResults;

/// <summary>
///     How a failure stores a property it does not know the value type of: the property itself,
///     read back by its type, and its label and value rendered for <see cref="Failure.ToString" />
///     while the types were still known.
/// </summary>
internal sealed record FailurePropertySlot(object Property, string Label, string? Rendered);
