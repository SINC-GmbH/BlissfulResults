using AwesomeAssertions;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Match leaves the rails through exactly one branch — without needing <c>BlissfulResults.CanThrow</c>.
/// </summary>
public class MatchExtensionTests
{
    [Fact]
    public void Takes_the_success_branch_of_a_successful_result()
        => MockResults
            .ThatWorked()
            .Match(() => "ok", Describe)
            .Should().Be("ok");

    [Fact]
    public void Takes_the_failure_branch_of_a_failed_result_with_every_failure()
        => Result
            .Fail([TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke()])
            .Match(() => "ok", Describe)
            .Should().Be("failed: TEST-1, TEST-3");

    [Fact]
    public void Hands_the_value_of_a_successful_generic_result_to_the_success_branch()
        => MockResults
            .GenericThatWorked()
            .Match(value => $"ok: {value}", Describe)
            .Should().Be($"ok: {MockResults.Value}");

    [Fact]
    public void Takes_the_failure_branch_of_a_failed_generic_result()
        => MockResults
            .GenericSomethingBroke()
            .Match(value => $"ok: {value}", Describe)
            .Should().Be("failed: TEST-1");

    [Fact]
    public async Task Covers_the_asynchronous_overloads_on_the_success_track()
    {
        (await MockResults
            .ThatWorked()
            .Match(() => Task.FromResult("ok"), DescribeAsync)).Should().Be("ok");
        (await MockResults
            .AsyncThatWorked()
            .Match(() => "ok", Describe)).Should().Be("ok");
        (await MockResults
            .AsyncThatWorked()
            .Match(() => Task.FromResult("ok"), DescribeAsync)).Should().Be("ok");
        (await MockResults
            .GenericThatWorked()
            .Match(Task.FromResult, DescribeAsync))
            .Should().Be(MockResults.Value);
        (await MockResults
            .AsyncGenericThatWorked()
            .Match(value => value, Describe))
            .Should().Be(MockResults.Value);
        (await MockResults
            .AsyncGenericThatWorked()
            .Match(Task.FromResult, DescribeAsync))
            .Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task Covers_the_asynchronous_overloads_on_the_failure_track()
    {
        (await MockResults
            .SomethingBroke()
            .Match(() => Task.FromResult("ok"), DescribeAsync))
            .Should().Be("failed: TEST-1");
        (await MockResults
            .AsyncSomethingBroke()
            .Match(() => "ok", Describe)).Should().Be("failed: TEST-1");
        (await MockResults
            .AsyncSomethingBroke()
            .Match(() => Task.FromResult("ok"), DescribeAsync))
            .Should().Be("failed: TEST-1");
        (await MockResults
            .GenericSomethingBroke()
            .Match(Task.FromResult, DescribeAsync))
            .Should().Be("failed: TEST-1");
        (await MockResults
            .AsyncGenericSomethingBroke()
            .Match(value => value, Describe))
            .Should().Be("failed: TEST-1");
        (await MockResults
            .AsyncGenericSomethingBroke()
            .Match(Task.FromResult, DescribeAsync))
            .Should().Be("failed: TEST-1");
    }

    [Fact]
    public async Task Async_branches_on_a_task_receiver_are_awaited_rather_than_nested()
    {
        Task<string> matched = MockResults
            .AsyncGenericThatWorked()
            .Match(
            async value => await Task.FromResult(value),
            async failures => await DescribeAsync(failures));

        (await matched).Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task A_branch_that_throws_synchronously_faults_the_task_rather_than_the_call()
    {
        Task<string> Throwing() => throw new InvalidOperationException("boom");
        Task<string> Throws(IReadOnlyList<Failure> _) => throw new InvalidOperationException("boom");

        var plain = MockResults
            .ThatWorked()
            .Match(Throwing, DescribeAsync);
        var generic = MockResults
            .GenericSomethingBroke()
            .Match(Task.FromResult, Throws);

        await plain
            .Awaiting(task => task)
            .Should().ThrowAsync<InvalidOperationException>();
        await generic
            .Awaiting(task => task)
            .Should().ThrowAsync<InvalidOperationException>();
    }

    private static string Describe(IReadOnlyList<Failure> failures)
        => $"failed: {string.Join(", ", failures.Select(failure => failure.ErrorCode))}";

    private static Task<string> DescribeAsync(IReadOnlyList<Failure> failures)
        => Task.FromResult(Describe(failures));
}
