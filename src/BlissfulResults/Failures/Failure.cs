using System.Text;

namespace BlissfulResults;

/// <summary>
///     Everything that can go wrong, in one strongly typed shape.
/// </summary>
/// <remarks>
///     <para>
///         A failure has a fixed set of known properties — the ones every consumer of this codebase
///         has turned out to need — and no open metadata dictionary. Whatever is genuinely specific
///         to one domain goes into a typed slot instead; see
///         <see cref="IFailureProperty{TSelf,TValue}" />.
///     </para>
///     <para>
///         Build one with <see cref="FailureBuilder" />. Instances are immutable and compare by value.
///     </para>
/// </remarks>
public sealed class Failure : IEquatable<Failure>
{
    private readonly IReadOnlyDictionary<Type, FailurePropertySlot> _properties;

    internal Failure(
        ErrorCode errorCode,
        string title,
        string? details,
        FailureSeverity severity,
        string? traceId,
        Exception? exception,
        FailureOrigin origin,
        IReadOnlyDictionary<Type, FailurePropertySlot>? properties)
    {
        ErrorCode = errorCode;
        Title = title;
        Details = details;
        Severity = severity;
        TraceId = traceId;
        Exception = exception;
        Origin = origin;
        _properties = properties ?? new Dictionary<Type, FailurePropertySlot>();
    }

    /// <summary>
    ///     The code identifying what went wrong.
    /// </summary>
    public ErrorCode ErrorCode { get; }

    /// <summary>
    ///     A short, human-readable summary.
    /// </summary>
    public string Title { get; }

    /// <summary>
    ///     The explanation behind the <see cref="Title" />, if one was given.
    /// </summary>
    public string? Details { get; }

    /// <summary>
    ///     How badly this failure is meant to be taken. Defaults to <see cref="FailureSeverity.Normal" />.
    /// </summary>
    public FailureSeverity Severity { get; }

    /// <summary>
    ///     The trace id of the activity that was running when the failure was created, if any.
    /// </summary>
    /// <remarks>
    ///     The id of the whole trace (<see cref="System.Diagnostics.Activity.RootId" />, the W3C trace
    ///     id), not the id of the single span, so it can be looked up directly in a tracing backend.
    /// </remarks>
    public string? TraceId { get; }

    /// <summary>
    ///     The exception this failure was created from, if it came from one.
    /// </summary>
    /// <remarks>
    ///     A failure carrying an exception is still an ordinary failure.
    /// </remarks>
    public Exception? Exception { get; }

    /// <summary>
    ///     Where in the source this failure was created.
    /// </summary>
    public FailureOrigin Origin { get; }

    /// <summary>
    ///     Reads a typed slot.
    /// </summary>
    /// <typeparam name="TProperty">The property type identifying the slot.</typeparam>
    /// <typeparam name="TValue">The type of the value in the slot.</typeparam>
    /// <returns>The value, or <c>default</c> when this failure does not carry the slot.</returns>
    /// <remarks>
    ///     For a value type, <c>default</c> is indistinguishable from a carried value such as <c>0</c>;
    ///     use <see cref="HasProperty{TProperty,TValue}" /> to tell them apart.
    /// </remarks>
    public TValue? GetProperty<TProperty, TValue>()
        where TProperty : IFailureProperty<TProperty, TValue>
        => _properties.TryGetValue(typeof(TProperty), out var slot)
            ? ((TProperty)slot.Property).Value
            : default;

    /// <summary>
    ///     Whether this failure carries the given typed slot.
    /// </summary>
    /// <typeparam name="TProperty">The property type identifying the slot.</typeparam>
    /// <typeparam name="TValue">The type of the value in the slot.</typeparam>
    /// <returns><c>true</c> when the slot is present.</returns>
    public bool HasProperty<TProperty, TValue>()
        where TProperty : IFailureProperty<TProperty, TValue>
        => _properties.ContainsKey(typeof(TProperty));

    internal IEnumerable<TValue> EnumerateProperty<TProperty, TValue>()
        where TProperty : IFailureProperty<TProperty, TValue>
        => _properties.TryGetValue(typeof(TProperty), out var slot)
            ? [((TProperty)slot.Property).Value]
            : [];

    /// <summary>
    ///     Whether this failure says the same thing as another one.
    /// </summary>
    /// <param name="other">The failure to compare with.</param>
    /// <returns><c>true</c> when they are equal.</returns>
    /// <remarks>
    ///     <see cref="Origin" /> and <see cref="TraceId" /> are deliberately left out: they record
    ///     where and during which activity a failure was created, not what went wrong. Two failures
    ///     stating the same thing from two different lines or requests are equal — which is what
    ///     makes it possible to assert against an expected failure at all.
    ///     <see cref="Exception" /> is compared by reference, as exceptions are.
    /// </remarks>
    public bool Equals(Failure? other)
        => other is not null
            && ErrorCode == other.ErrorCode
            && Title == other.Title
            && Details == other.Details
            && Severity == other.Severity
            && ReferenceEquals(Exception, other.Exception)
            && PropertiesEqual(_properties, other._properties);

    /// <inheritdoc />
    public override bool Equals(object? obj)
        => obj is Failure other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
        => HashCode.Combine(ErrorCode, Title, Details, Severity);

    /// <summary>
    ///     A multi-line, diagnostic rendering of this failure and everything it carries.
    /// </summary>
    /// <remarks>
    ///     A code of a type derived from <see cref="ErrorCode" /> is prefixed with that type's name, as
    ///     in <c>OrderErrorCode ORD-1: Title</c>: such a code never equals a plain one with the same
    ///     text, so the rendering must not make them look the same.
    /// </remarks>
    /// <returns>The rendering.</returns>
    public override string ToString()
    {
        var builder = new StringBuilder();
        if (ErrorCode.GetType() is var codeType
            && codeType != typeof(ErrorCode)
            && codeType != typeof(InternalErrorCode))
        {
            builder
                .Append(codeType.Name)
                .Append(' ');
        }

        builder
            .Append(ErrorCode)
            .Append(": ")
            .AppendLine(Title);
        AppendLineIfPresent(builder, "Details", Details);
        builder
            .Append("  Severity: ")
            .AppendLine(Severity.ToString());
        AppendLineIfPresent(builder, "TraceId", TraceId);
        AppendLineIfPresent(builder, "Origin", Origin.ToString());
        AppendLineIfPresent(builder, "Exception", Exception?.ToString());

        foreach (var slot in _properties.Values)
        {
            AppendLineIfPresent(builder, slot.Label, slot.Rendered);
        }

        return builder
            .ToString()
            .TrimEnd();
    }

    private static void AppendLineIfPresent(StringBuilder builder, string label, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            builder
                .Append("  ")
                .Append(label)
                .Append(": ")
                .AppendLine(value);
        }
    }

    private static bool PropertiesEqual(
        IReadOnlyDictionary<Type, FailurePropertySlot> left,
        IReadOnlyDictionary<Type, FailurePropertySlot> right)
        => left.Count == right.Count
            && left.All(entry =>
                right.TryGetValue(entry.Key, out var slot) && entry.Value.Equals(slot));
}
