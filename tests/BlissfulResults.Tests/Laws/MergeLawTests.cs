using AwesomeAssertions;
using BlissfulResults.CanThrow;
using FsCheck.Xunit;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     Merging accumulates: results form a monoid under <c>Merge</c>, with <c>Ok</c> as its identity.
/// </summary>
[Properties(Arbitrary = [typeof(Arbitraries)])]
public sealed class MergeLawTests
{
    [Property]
    public void Merge_is_associative(Result a, Result b, Result c)
    {
        var flat = Result.Merge(a, b, c);

        Result
            .Merge(Result.Merge(a, b), c)
            .ShouldBeSameAs(flat);
        Result
            .Merge(a, Result.Merge(b, c))
            .ShouldBeSameAs(flat);
    }

    [Property]
    public void Ok_is_the_identity_of_Merge(Result result)
    {
        Result
            .Merge(Result.Ok(), result)
            .ShouldBeSameAs(result);
        Result
            .Merge(result, Result.Ok())
            .ShouldBeSameAs(result);
    }

    [Property]
    public void Merge_keeps_every_failure_in_order(Result[] results)
        => Result
            .Merge(results).Failures
            .Should().Equal(results.SelectMany(result => result.Failures), ReferenceEquals);

    [Property]
    public void Merge_succeeds_exactly_when_every_input_does(Result[] results)
        => Result
            .Merge(results).IsSuccess
            .Should().Be(results.All(result => result.IsSuccess));

    [Property]
    public void The_severity_of_a_merge_is_the_highest_of_its_inputs(Result a, Result b)
        => Result
            .Merge(a, b)
            .GetSeverity()
            .Should().Be((FailureSeverity)Math.Max((int)a.GetSeverity(), (int)b.GetSeverity()));

    [Property]
    public void Merge_commutes_with_DropValue(Result<int>[] results)
        => Result
            .Merge(results)
            .DropValue()
            .ShouldBeSameAs(Result.Merge(results.Select(result => result.DropValue())));

    // Generated from values, because an array of random results almost never succeeds as a whole.
    [Property]
    public void A_generic_merge_keeps_every_value_in_order(int[] values)
        => Result
            .Merge(values.Select(Result.Ok)).Value
            .Should().Equal(values);
}
