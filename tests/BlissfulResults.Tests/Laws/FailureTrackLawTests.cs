using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The two laws that hold across every combinator in the library, asserted in one place instead
///     of once per overload: a failed input short-circuits, and failures never vanish.
/// </summary>
/// <remarks>
///     Every delegate handed to a combinator here throws when invoked. A passing test therefore
///     proves two things at once: the failure was forwarded, and nothing ran on the way.
/// </remarks>
public class FailureTrackLawTests
{
    private static readonly InvalidOperationException Ran = new("the operation ran on a failed input");

    public static TheoryData<string, Func<Result<string>, Task<ResultBase>>> GenericCombinators()
        => new()
        {
            {
                "Bind",
                async input => await Task.FromResult(
                    input.Bind((Func<string, Result<int>>)(_ => throw Ran)))
            },
            {
                "Map",
                async input => await Task.FromResult(input.Map((Func<string, int>)(_ => throw Ran)))
            },
            {
                "Map",
                async input => await input.Map((Func<string, Task<int>>)(_ => throw Ran))
            },
            {
                "Ensure",
                async input => await Task.FromResult(
                    input.Ensure(
                        (Func<string, bool>)(_ => throw Ran),
                        (Func<string, Failure>)(_ => throw Ran)))
            },
            {
                "Tap",
                async input => await Task.FromResult(input.Tap((Func<string, Result>)(_ => throw Ran)))
            },
            {
                "TapIf",
                async input => await Task.FromResult(
                    input.TapIf(
                        (Func<string, bool>)(_ => throw Ran),
                        (Func<string, Result>)(_ => throw Ran)))
            },
            {
                "TapIfElse",
                async input => await Task.FromResult(
                    input.TapIfElse(
                        (Func<string, bool>)(_ => throw Ran),
                        (Func<string, Result>)(_ => throw Ran),
                        (Func<string, Result>)(_ => throw Ran)))
            },
            {
                "TapIfOfType",
                async input => await Task.FromResult(
                    input.TapIfOfType<string, string>((Func<string, Result>)(_ => throw Ran)))
            },
            {
                "Do",
                async input => await Task.FromResult(input.Do((Action<string>)(_ => throw Ran)))
            },
            {
                "DoIf",
                async input => await Task.FromResult(
                    input.DoIf((Func<string, bool>)(_ => throw Ran), (Action<string>)(_ => throw Ran)))
            },
            {
                "DoIfOfType",
                async input => await Task.FromResult(
                    input.DoIfOfType<string, string>((Action<string>)(_ => throw Ran)))
            },
            {
                "Append",
                async input => await Task.FromResult(input.Append((Func<string, int>)(_ => throw Ran)))
            },
            {
                "Choose",
                async input => await Task.FromResult(
                    input.Choose(
                        (Func<string, bool>)(_ => throw Ran),
                        (Func<string, Result<int>>)(_ => throw Ran),
                        (Func<string, Result<int>>)(_ => throw Ran)))
            },
            { "Flatten", async input => await Task.FromResult(
                input
                    .Map(Result.Ok)
                    .Flatten()) },
            { "DropValue", async input => await Task.FromResult(input.DropValue()) },
            { "Reshape<TNew>", async input => await Task.FromResult(input.Reshape<string, int>()) }
        };

    public static TheoryData<string, Func<Result, Task<ResultBase>>> NonGenericCombinators()
        => new()
        {
            { "Bind", async input => await Task.FromResult(input.Bind((Func<Result>)(() => throw Ran))) },
            {
                "Bind to generic",
                async input => await Task.FromResult(input.Bind((Func<Result<int>>)(() => throw Ran)))
            },
            { "Tap", async input => await Task.FromResult(input.Tap((Func<Result>)(() => throw Ran))) },
            { "Do", async input => await Task.FromResult(input.Do((Action)(() => throw Ran))) },
            { "Produce", async input => await Task.FromResult(input.Produce((Func<int>)(() => throw Ran))) }
        };

    [Theory]
    [MemberData(nameof(GenericCombinators))]
    public async Task A_failed_generic_input_short_circuits_and_keeps_its_failures(
        string combinator,
        Func<Result<string>, Task<ResultBase>> apply)
    {
        var result = await apply(MockResults.GenericSomethingBroke());

        result.IsFailure.Should().BeTrue($"{combinator} must forward a failed input");
        result.Failures.Should().Equal(
            [TestFailures.SomethingBroke()],
            $"{combinator} must not lose or alter the failures it forwards");
    }

    [Theory]
    [MemberData(nameof(NonGenericCombinators))]
    public async Task A_failed_non_generic_input_short_circuits_and_keeps_its_failures(
        string combinator,
        Func<Result, Task<ResultBase>> apply)
    {
        var result = await apply(MockResults.SomethingBroke());

        result.IsFailure.Should().BeTrue($"{combinator} must forward a failed input");
        result.Failures.Should().Equal(
            [TestFailures.SomethingBroke()],
            $"{combinator} must not lose or alter the failures it forwards");
    }

    [Fact]
    public async Task A_successful_chain_of_side_effects_forwards_the_value_untouched()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Do(_ => { })
            .DoIf(_ => true, _ => { })
            .Tap(_ => Result.Ok())
            .TapIf(_ => true, _ => Result.Ok())
            .TapIfElse(_ => true, _ => Result.Ok(), _ => Result.Ok())
            .IfFailed(_ => throw new InvalidOperationException("the result was not failed"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        result.Failures.Should().BeEmpty();
    }

    [Fact]
    public void A_successful_result_can_never_carry_a_failure()
    {
        // There is no API that produces one: Ok takes no failures, Fail demands at least one,
        // and those two tracks are the only states a result has.
        Result
            .Ok().Failures
            .Should().BeEmpty();
        Result
            .Ok("value").Failures
            .Should().BeEmpty();
        Result
            .Fail(TestFailures.SomethingBroke()).Failures
            .Should().NotBeEmpty();
    }
}
