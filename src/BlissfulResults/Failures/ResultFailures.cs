namespace BlissfulResults;

/// <summary>
///     The failures the library itself produces. Consumers can match on the error codes.
/// </summary>
public static class ResultFailures
{
    /// <summary>
    ///     The error code of the failure produced when <c>FirstSuccessful</c> is handed no links.
    /// </summary>
    public static ErrorCode NoLinksProvidedErrorCode { get; } = new("BlissfulResults-NoLinksProvided");

    internal static Failure NoLinksProvided()
        => FailureBuilder
            .For(
                NoLinksProvidedErrorCode,
                "No links provided",
                "FirstSuccessful was called with an empty sequence of links, so there was nothing to try.")
            .WithSeverity(FailureSeverity.High)
            .BuildFailure();
}
