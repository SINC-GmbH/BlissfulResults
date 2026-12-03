namespace BlissfulResults;

/// <summary>
///     The failures the library itself produces. Consumers can match on the error codes.
/// </summary>
/// <remarks>
///     Their <see cref="Failure.Origin" /> is the consumer's call that led to them, not a line in this
///     library.
/// </remarks>
public static class ResultFailures
{
    /// <summary>
    ///     The error code of the failure produced when <c>FirstSuccessful</c> is handed no links.
    /// </summary>
    public static ErrorCode NoLinksProvidedErrorCode { get; } = new InternalErrorCode("BlissfulResults-NoLinksProvided");

    internal static Failure NoLinksProvided(FailureOrigin callSite)
        => FailureBuilder
            .For(
                NoLinksProvidedErrorCode,
                "No links provided",
                filePath: callSite.FilePath,
                lineNumber: callSite.LineNumber)
            .WithDetails("FirstSuccessful was called with an empty sequence of links, so there was nothing to try.")
            .WithOrigin(callSite)
            .WithSeverity(FailureSeverity.High)
            .BuildFailure();
}
