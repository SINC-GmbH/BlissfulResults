using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     One of two may-fail side effects runs, depending on the condition; the value is forwarded either way.
/// </summary>
public class TapIfElseExtensionTests
{
    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIfElse(_ => false, value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void sync_result_sync_condition_sync_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => false, value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_sync_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => false, value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => false, value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => false, value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => false, value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.Fail(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => false, value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => false, value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => true, value => spy.FailAsync(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.Succeed(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.Succeed(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.Fail(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.SucceedAsync(value), value => other.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_sync_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_runs_the_true_branch_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.WasInvoked.Should().BeTrue();
        other.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_runs_the_false_branch_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(false), value => spy.SucceedAsync(value), value => other.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_fails_when_the_executed_branch_fails()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_true_branch_async_false_branch_runs_neither_branch_when_the_input_failed()
    {
        var spy = new SideEffectSpy();
        var other = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIfElse(_ => Task.FromResult(true), value => spy.FailAsync(value), value => other.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
        other.WasInvoked.Should().BeFalse();
    }
}
