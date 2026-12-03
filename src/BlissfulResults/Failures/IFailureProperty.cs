namespace BlissfulResults;

/// <summary>
///     The extension point of <see cref="Failure" />: a strongly typed, self-describing slot that
///     carries a value the library does not know about.
/// </summary>
/// <typeparam name="TSelf">The implementing type itself.</typeparam>
/// <typeparam name="TValue">The type of the value carried in the slot.</typeparam>
/// <remarks>
///     <para>
///         A failure has a fixed set of known properties. Anything beyond them is modelled as a
///         property type rather than as a dictionary entry: the type itself identifies the slot, so
///         reading it requires naming the type and cannot go wrong at runtime over a mistyped,
///         differently cased or shared key.
///     </para>
///     <para>
///         Two failures carrying the slot are equal when the values are: only <see cref="Value" />
///         is compared, and a value that is a sequence is compared by its elements, in any order,
///         and rendered as them, so collection-valued slots need no equality or <c>ToString</c> of
///         their own.
///     </para>
///     <para>
///         Implement it as a <c>record</c> wrapping the value:
///         <code>
/// public sealed record ObjectIdProperty(string Value) : IFailureProperty&lt;ObjectIdProperty, string&gt;
/// {
///     public static Func&lt;IEnumerable&lt;string&gt;, string?&gt; Aggregator =&gt; Aggregators.FirstOrDefault&lt;string&gt;();
/// }
///         </code>
///     </para>
/// </remarks>
public interface IFailureProperty<TSelf, TValue>
    where TSelf : IFailureProperty<TSelf, TValue>
{
    /// <summary>
    ///     The name the slot is shown under in <see cref="Failure.ToString" />. It plays no part in
    ///     identifying the slot, which is the property type itself.
    /// </summary>
    /// <remarks>
    ///     Defaults to the type name without a trailing <c>Property</c>, so <c>ObjectIdProperty</c> is
    ///     shown as <c>ObjectId</c>. Declare a static <c>Label</c> to show it under another name.
    /// </remarks>
    static virtual string Label
        => FailurePropertyLabel<TSelf>.Value;

    /// <summary>
    ///     Collapses the values found across several failures into one, for reads on a result
    ///     rather than on a single failure.
    /// </summary>
    static abstract Func<IEnumerable<TValue>, TValue?> Aggregator { get; }

    /// <summary>
    ///     The value carried in the slot.
    /// </summary>
    TValue Value { get; }
}
