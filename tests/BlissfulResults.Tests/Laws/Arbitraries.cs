using FsCheck;
using FsCheck.Fluent;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The random inputs of the property-based tests.
/// </summary>
/// <remarks>
///     Failures are drawn from a small, fixed pool. So duplicates are common, and a generated function
///     returns the same instances every time it is called, which lets the laws compare by reference.
/// </remarks>
internal static class Arbitraries
{
    // Every failure has a trace id of its own, which Failure.Equals ignores: some of these are equal, none are the same.
    private static readonly Failure[] Pool =
    [
        .. from code in new[] { TestFailures.BrokeCode, TestFailures.OtherCode }
           from severity in new[] { FailureSeverity.Unspecified, FailureSeverity.Low, FailureSeverity.Critical }
           from traceId in new[] { "trace-1", "trace-2" }
           select FailureBuilder
               .For(code, "Generated")
               .WithSeverity(severity)
               .WithTraceId(traceId)
               .Build()
    ];

    public static Arbitrary<Failure> Failures()
        => AnyFailure.ToArbitrary();

    public static Arbitrary<Result> Results()
        => AnyResult.ToArbitrary();

    public static Arbitrary<Result<T>> GenericResults<T>(Arbitrary<T> values)
        => ResultOf(values.Generator).ToArbitrary();

    internal static Arbitrary<Script> Scripts()
        => (from input in ResultOf(AnyValue)
            from unitInput in AnyResult
            from condition in Gen.Elements(true, false)
            from step in ResultOf(AnyText)
            from otherStep in ResultOf(AnyText)
            from effect in AnyResult
            from otherEffect in AnyResult
            from text in AnyText
            from failure in AnyFailure
            select new Script(
                input,
                unitInput,
                condition,
                step,
                otherStep,
                effect,
                otherEffect,
                text,
                failure))
            .ToArbitrary();

    /// <summary>Scripts whose inputs have both failed, with the same failures.</summary>
    internal static Arbitrary<Script> FailedScripts()
        => (from script in Scripts().Generator
            from input in FailedResultOf<object?>()
            select script with { Input = input, UnitInput = input.DropValue() })
            .ToArbitrary();

    private static Gen<Failure> AnyFailure
        => Gen.Elements(Pool);

    private static Gen<string> AnyText
        => Gen.Elements("a", "b", "c");

    // An int, a string or null, so that checks on the type and on null go both ways.
    private static Gen<object?> AnyValue
        => Gen.Elements<object?>(1, 2, "a", "b", null);

    private static Gen<Result> AnyResult
        => ResultOf(Gen.Constant(0)).Select(result => result.DropValue());

    private static Gen<Result<T>> ResultOf<T>(Gen<T> values)
        => Gen.OneOf(
            values.Select(Result.Ok),
            FailedResultOf<T>());

    private static Gen<Result<T>> FailedResultOf<T>()
        => from first in AnyFailure
           from count in Gen.Choose(0, 2)
           from remaining in AnyFailure.ArrayOf(count)
           select Result.Fail<T>(first, remaining);
}
