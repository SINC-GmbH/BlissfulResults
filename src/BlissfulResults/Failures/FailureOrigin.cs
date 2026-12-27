using System.Runtime.CompilerServices;

namespace BlissfulResults;

/// <summary>
///     Where in the source a <see cref="Failure" /> was created.
/// </summary>
/// <remarks>
///     <para>
///         Captured automatically by <see cref="FailureBuilder" /> from the caller's compile-time
///         information, so a failure can always be traced back to the line that produced it without
///         anyone having to write that line number down.
///     </para>
///     <para>
///         <c>default(FailureOrigin)</c> behaves exactly like <see cref="Unknown" />: its file
///         path reads as empty, it renders the same, and the two are equal.
///     </para>
/// </remarks>
public readonly record struct FailureOrigin
{
    private FailureOrigin(string filePath, int lineNumber)
    {
        FilePath = filePath;
        LineNumber = lineNumber;
    }

    /// <summary>
    ///     The source file that created the failure.
    /// </summary>
    public string FilePath => field ?? string.Empty;

    /// <summary>
    ///     The line in <see cref="FilePath" /> that created the failure.
    /// </summary>
    public int LineNumber { get; }

    /// <summary>
    ///     An origin that could not be determined.
    /// </summary>
    public static FailureOrigin Unknown { get; } = new(string.Empty, 0);

    /// <summary>
    ///     Captures the origin of the calling code.
    /// </summary>
    /// <param name="filePath">Filled in by the compiler.</param>
    /// <param name="lineNumber">Filled in by the compiler.</param>
    /// <returns>The captured origin.</returns>
    public static FailureOrigin Capture(
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new(filePath.GuardNotNull(), lineNumber);

    /// <inheritdoc />
    /// <remarks>Compares through the properties, so <c>default</c> equals <see cref="Unknown" />.</remarks>
    public bool Equals(FailureOrigin other)
        => FilePath == other.FilePath
            && LineNumber == other.LineNumber;

    /// <inheritdoc />
    public override int GetHashCode()
        => HashCode.Combine(FilePath, LineNumber);

    /// <inheritdoc />
    public override string ToString()
        => LineNumber == 0 && FilePath.Length == 0
            ? string.Empty
            : $"{FilePath}:{LineNumber}";
}
