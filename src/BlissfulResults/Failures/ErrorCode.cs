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
/// </remarks>
public sealed record ErrorCode
{
    /// <summary>
    ///     Creates an error code.
    /// </summary>
    /// <param name="value">The code. Must not be empty or whitespace.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value" /> is empty or whitespace.</exception>
    public ErrorCode(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    private ErrorCode(string value, bool _)
        => Value = value;

    /// <summary>
    ///     What <see cref="ResultBase.GetErrorCode" /> reports on the success track, where there is no
    ///     failure to take a code from.
    /// </summary>
    public static ErrorCode None { get; } = new(string.Empty, false);

    /// <summary>
    ///     What <see cref="ResultBase.GetErrorCode" /> reports when the failures carry different codes.
    /// </summary>
    public static ErrorCode Multiple { get; } = new("Multiple error codes present", false);

    /// <summary>
    ///     The code itself.
    /// </summary>
    public string Value { get; }

    /// <summary>
    ///     The code itself.
    /// </summary>
    /// <returns><see cref="Value" />.</returns>
    public override string ToString()
        => Value;
}
