using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;
using FsCheck;
using FsCheck.Fluent;

using static BlissfulResults.Tests.Laws.OverloadFamily;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The two laws that hold across every combinator in the library, asserted in one place instead
///     of once per overload:
///     - a failed input short-circuits
///     - and failures never vanish.
/// </summary>
public sealed class FailureTrackLawTests
{
    // The combinators whose job is to run on the failure track, so these laws do not apply to them.
    private static readonly string[] FailureTrackCombinators = ["FirstSuccessful", "IfFailed", "Match"];

    [Theory]
    [MemberData(nameof(Reshape))]
    [MemberData(nameof(OverloadFamilies.Append), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Bind), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Choose), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Do), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.DoIf), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.DoIfOfType), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Conversion), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Ensure), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Flatten), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Map), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Produce), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Tap), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIf), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIfElse), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIfOfType), MemberType = typeof(OverloadFamilies))]
    public void A_failed_input_short_circuits_and_keeps_its_failures(OverloadFamily family)
        => Prop
            .ForAll(Arbitraries.FailedScripts(), script => ShortCircuit(family, script))
            .Check(Config.QuickThrowOnFailure.WithQuietOnSuccess(true));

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

    [Fact]
    public void Every_overload_has_a_law()
    {
        var covered = OverloadFamilies
            .CheckedBy(GetType(), nameof(A_failed_input_short_circuits_and_keeps_its_failures))
            .SelectMany(family => family.All)
            .Select(overload => Overloads.GetIdentity(overload.Method))
            .ToArray();

        Overloads
            .All()
            .Where(method => !FailureTrackCombinators.Contains(method.Name))
            .Append(typeof(Result<>).GetMethod(nameof(Result<>.DropValue))!)
            .Where(method => !covered.Contains(Overloads.GetIdentity(method)))
            .Select(Overloads.GetSignature)
            .Should().BeEmpty("every short-circuiting overload needs a law");
        covered.Should().OnlyHaveUniqueItems("each overload needs exactly one law");
    }

    // Not among the OverloadFamilies, because these throw on a successful input.
    public static TheoryData<OverloadFamily> Reshape()
        =>
        [
            Family(
                s => s.Input.Reshape<object?, string>(),
                s => s.InputAsync.Reshape<object?, string>()),
            Family(s => s.UnitInput.Reshape<string>())
        ];

    private static async Task ShortCircuit(OverloadFamily family, Script script)
    {
        foreach (var overload in family.All)
        {
            var scenario = new Scenario(script);
            var result = (ResultBase)(await overload.Run(scenario))!;

            scenario.AnyDelegateStarted.Should().BeFalse($"{overload} must not run anything on a failed input");
            result.IsFailure.Should().BeTrue($"{overload} must forward a failed input");
            result.Failures.Should().Equal(
                script.Input.Failures,
                ReferenceEquals,
                $"{overload} must not lose or alter the failures it forwards");
        }
    }
}
