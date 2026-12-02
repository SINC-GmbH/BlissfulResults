using System.Reflection;
using System.Runtime.CompilerServices;

namespace BlissfulResults;

/// <summary>
///     Where in the source a <see cref="Failure" /> was created.
/// </summary>
/// <param name="AssemblyName">The assembly that created the failure.</param>
/// <param name="FilePath">The source file that created the failure.</param>
/// <param name="LineNumber">The line in <paramref name="FilePath" /> that created the failure.</param>
/// <remarks>
///     Captured automatically by <see cref="FailureBuilder" /> from the caller's compile-time
///     information, so a failure can always be traced back to the line that produced it without
///     anyone having to write that line number down.
/// </remarks>
public readonly record struct FailureOrigin(string AssemblyName, string FilePath, int LineNumber)
{
    /// <summary>
    ///     The assembly that created the failure.
    /// </summary>
    public string AssemblyName { get; init; } = AssemblyName.GuardNotNull();

    /// <summary>
    ///     The source file that created the failure.
    /// </summary>
    public string FilePath { get; init; } = FilePath.GuardNotNull();

    /// <summary>
    ///     An origin that could not be determined.
    /// </summary>
    public static FailureOrigin Unknown { get; } = new(string.Empty, string.Empty, 0);

    /// <summary>
    ///     Captures the origin of the calling code.
    /// </summary>
    /// <param name="callingAssembly">
    ///     The assembly to attribute the failure to. Pass the assembly of the code that created the
    ///     failure — never the assembly of the library creating it on that code's behalf.
    /// </param>
    /// <param name="filePath">Filled in by the compiler.</param>
    /// <param name="lineNumber">Filled in by the compiler.</param>
    /// <returns>The captured origin.</returns>
    public static FailureOrigin Capture(
        Assembly? callingAssembly,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new(callingAssembly?.GetName().Name ?? string.Empty, filePath.GuardNotNull(), lineNumber);

    /// <inheritdoc />
    public override string ToString()
        => (LineNumber == 0 && FilePath.Length == 0, AssemblyName.Length == 0) switch
        {
            (true, _) => AssemblyName,
            (false, true) => $"{FilePath}:{LineNumber}",
            (false, false) => $"{AssemblyName} ({FilePath}:{LineNumber})"
        };
}
