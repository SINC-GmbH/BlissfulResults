using Blissful = BlissfulResults;
using Fluent = FluentResults;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     The same failure in both libraries: an error code and a title. FluentResults carries the code
///     as metadata, the usual FluentResults idiom.
/// </summary>
internal static class Samples
{
    public const string ErrorCode = "ORD-1042";
    public static readonly Blissful.ErrorCode BlissfulErrorCode = new(ErrorCode);
    public const string Title = "Order not found";
    public const int Value = 42;

    public static Blissful.Failure BlissfulFailure()
        => FailureBuilder
            .For(BlissfulErrorCode, Title)
            .BuildFailure();

    public static Fluent.Error FluentError()
        => new Fluent.Error(Title).WithMetadata("ErrorCode", ErrorCode);
}
