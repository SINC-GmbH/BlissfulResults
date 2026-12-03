namespace BlissfulResults;

/// <summary>
///     The code identifying what went wrong.
/// </summary>
/// <remarks>
///     Declare each code once, typically as a static field next to the failures that use it:
///     <code>
/// public static readonly ErrorCode OrderNotFound = new("ORD-1042");
///     </code>
///     There is deliberately no conversion from <see cref="string" />, so a code cannot be mixed up
///     with a title or a detail.
///     <para>
///         The type is part of a code's identity: a code of a derived type never equals a plain
///         <see cref="ErrorCode" />, or a code of another derived type, carrying the same text. Derive
///         a type to namespace codes. Only the text survives serialization, though, so a code read
///         back from a log or a response is a plain <see cref="ErrorCode" />, and comparing it with a
///         derived one is always <c>false</c>.
///     </para>
/// </remarks>
public record ErrorCode
{
    /// <summary>
    ///     Creates an error code.
    /// </summary>
    /// <param name="value">The code. Must not be empty or whitespace.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value" /> is empty or whitespace.</exception>
    public ErrorCode(string value)
        : this(value, skipValidation: false)
    {
    }

    private protected ErrorCode(string value, bool skipValidation)
    {
        if (!skipValidation)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
        }

        Value = value;
    }

    /// <summary>
    ///     What <see cref="ResultBase.GetErrorCode" /> reports on the success track, where there is no
    ///     failure to take a code from.
    /// </summary>
    public static ErrorCode None { get; } = new InternalErrorCode(string.Empty);

    /// <summary>
    ///     What <see cref="ResultBase.GetErrorCode" /> reports when the failures carry different codes.
    /// </summary>
    /// <remarks>
    ///     A code created with the same text is not equal to this one: records only compare equal when
    ///     their types match, and the type of this one cannot be constructed outside the library.
    /// </remarks>
    public static ErrorCode Multiple { get; } = new InternalErrorCode("Multiple error codes present");

    /// <summary>
    ///     The code itself.
    /// </summary>
    public string Value { get; }

    /// <summary>
    ///     The code itself.
    /// </summary>
    /// <returns><see cref="Value" />.</returns>
    public sealed override string ToString()
        => Value;
}
