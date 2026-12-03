using AwesomeAssertions;

namespace BlissfulResults.Tests;

/// <summary>
///     Results compare by value, like the failures they carry.
/// </summary>
public class ResultEqualityTests
{
    [Fact]
    public void Successes_are_equal()
        => Result.Ok().Should().Be(Result.Ok());

    [Fact]
    public void Failures_with_equal_failures_are_equal()
    {
        var one = Result.Fail(TestFailures.SomethingBroke());
        var same = Result.Fail(TestFailures.SomethingBroke());

        one.Should().Be(same);
        one
            .GetHashCode()
            .Should().Be(same.GetHashCode());
    }

    [Fact]
    public void A_success_is_not_a_failure()
        => Result.Ok().Should().NotBe(Result.Fail(TestFailures.SomethingBroke()));

    [Fact]
    public void The_order_of_the_failures_counts()
        => Result
            .Fail([TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke()])
            .Should().NotBe(Result.Fail([TestFailures.SomethingElseBroke(), TestFailures.SomethingBroke()]));

    [Fact]
    public void Generic_successes_compare_by_value()
    {
        Result.Ok("value").Should().Be(Result.Ok("value"));
        Result
            .Ok("value")
            .GetHashCode()
            .Should().Be(Result.Ok("value").GetHashCode());
        Result.Ok("value").Should().NotBe(Result.Ok("other"));
    }

    [Fact]
    public void Generic_failures_compare_by_their_failures()
        => Result
            .Fail<string>(TestFailures.SomethingBroke())
            .Should().Be(Result.Fail<string>(TestFailures.SomethingBroke()));

    [Fact]
    public void A_generic_success_is_not_a_failure()
        => Result
            .Ok<string>(null!)
            .Should().NotBe(Result.Fail<string>(TestFailures.SomethingBroke()));
}
