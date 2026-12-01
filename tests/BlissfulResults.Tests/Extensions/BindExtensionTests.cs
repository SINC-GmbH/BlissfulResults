using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Bind continues a successful result with the next may-fail step, and short-circuits a failed one.
/// </summary>
public class BindExtensionTests
{
    [Fact]
    public void generic_to_generic_sync_result_sync_continuation_continues_a_successful_input()
    {
        var result = MockResults
            .GenericThatWorked()
            .Bind(value => Result.Ok(value.Length));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public void generic_to_generic_sync_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = MockResults
            .GenericSomethingBroke()
            .Bind(value => Result.Ok(value.Length));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void generic_to_generic_sync_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = MockResults
            .GenericThatWorked()
            .Bind(_ => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_generic_sync_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Bind(value => Task.FromResult(Result.Ok(value.Length)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task generic_to_generic_sync_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Bind(value => Task.FromResult(Result.Ok(value.Length)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_generic_sync_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_generic_async_result_sync_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(value => Result.Ok(value.Length));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task generic_to_generic_async_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Bind(value => Result.Ok(value.Length));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_generic_async_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_generic_async_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(value => Task.FromResult(Result.Ok(value.Length)));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task generic_to_generic_async_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Bind(value => Task.FromResult(Result.Ok(value.Length)));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_generic_async_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Fail<int>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void generic_to_non_generic_sync_result_sync_continuation_continues_a_successful_input()
    {
        var result = MockResults
            .GenericThatWorked()
            .Bind(_ => Result.Ok());

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void generic_to_non_generic_sync_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = MockResults
            .GenericSomethingBroke()
            .Bind(_ => Result.Ok());

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void generic_to_non_generic_sync_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = MockResults
            .GenericThatWorked()
            .Bind(_ => Result.Fail(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_sync_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Ok()));

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task generic_to_non_generic_sync_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .GenericSomethingBroke()
            .Bind(_ => Task.FromResult(Result.Ok()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_sync_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Fail(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_sync_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Result.Ok());

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Bind(_ => Result.Ok());

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Result.Fail(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Ok()));

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Bind(_ => Task.FromResult(Result.Ok()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task generic_to_non_generic_async_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncGenericThatWorked()
            .Bind(_ => Task.FromResult(Result.Fail(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void non_generic_to_non_generic_sync_result_sync_continuation_continues_a_successful_input()
    {
        var result = MockResults
            .ThatWorked()
            .Bind(() => Result.Ok());

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void non_generic_to_non_generic_sync_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = MockResults
            .SomethingBroke()
            .Bind(() => Result.Ok());

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void non_generic_to_non_generic_sync_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = MockResults
            .ThatWorked()
            .Bind(() => Result.Fail(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_sync_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .ThatWorked()
            .Bind(() => Task.FromResult(Result.Ok()));

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_to_non_generic_sync_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .SomethingBroke()
            .Bind(() => Task.FromResult(Result.Ok()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_sync_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .ThatWorked()
            .Bind(() => Task.FromResult(Result.Fail(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_sync_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Result.Ok());

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncSomethingBroke()
            .Bind(() => Result.Ok());

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Result.Fail(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Task.FromResult(Result.Ok()));

        result.IsSuccess.Should().BeTrue();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncSomethingBroke()
            .Bind(() => Task.FromResult(Result.Ok()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_non_generic_async_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Task.FromResult(Result.Fail(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void non_generic_to_generic_sync_result_sync_continuation_continues_a_successful_input()
    {
        var result = MockResults
            .ThatWorked()
            .Bind(() => Result.Ok("produced"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("produced");
    }

    [Fact]
    public void non_generic_to_generic_sync_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = MockResults
            .SomethingBroke()
            .Bind(() => Result.Ok("produced"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void non_generic_to_generic_sync_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = MockResults
            .ThatWorked()
            .Bind(() => Result.Fail<string>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_sync_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .ThatWorked()
            .Bind(() => Task.FromResult(Result.Ok("produced")));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("produced");
    }

    [Fact]
    public async Task non_generic_to_generic_sync_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .SomethingBroke()
            .Bind(() => Task.FromResult(Result.Ok("produced")));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_sync_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .ThatWorked()
            .Bind(() => Task.FromResult(Result.Fail<string>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_sync_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Result.Ok("produced"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("produced");
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_sync_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncSomethingBroke()
            .Bind(() => Result.Ok("produced"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_sync_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Result.Fail<string>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_async_continuation_continues_a_successful_input()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Task.FromResult(Result.Ok("produced")));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("produced");
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_async_continuation_forwards_the_failures_of_a_failed_input()
    {
        var result = await MockResults
            .AsyncSomethingBroke()
            .Bind(() => Task.FromResult(Result.Ok("produced")));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task non_generic_to_generic_async_result_async_continuation_propagates_a_failing_continuation()
    {
        var result = await MockResults
            .AsyncThatWorked()
            .Bind(() => Task.FromResult(Result.Fail<string>(TestFailures.SideEffectBroke())));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }
}
