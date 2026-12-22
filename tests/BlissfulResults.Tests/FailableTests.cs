using AwesomeAssertions;

namespace BlissfulResults.Tests;

public class FailableTests
{
    public static TheoryData<ResultBase> FailedResults =>
    [
        Result.Fail(TestFailures.SomethingBroke()),
        Result.Fail<string>(TestFailures.SomethingBroke()),
        Result.Fail<Failure>(TestFailures.SomethingBroke())
    ];

    [Theory]
    [MemberData(nameof(FailedResults))]
    public void Generic_code_can_fail_any_result<TResult>(TResult expected)
        where TResult : ResultBase, IFailable<TResult>
        => TResult.FromFailure(TestFailures.SomethingBroke())
            .Should().Be(expected);

    [Theory]
    [MemberData(nameof(FailedResults))]
    public void Failing_any_result_rejects_null<TResult>(TResult _)
        where TResult : ResultBase, IFailable<TResult>
    {
        var failing = () => TResult.FromFailure(null!);

        failing.Should().Throw<ArgumentNullException>();
    }
}
