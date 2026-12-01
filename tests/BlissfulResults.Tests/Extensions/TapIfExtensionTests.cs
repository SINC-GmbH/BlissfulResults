using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A may-fail side effect runs only when the condition on the value holds.
/// </summary>
public class TapIfExtensionTests
{
    [Fact]
    public void sync_result_sync_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIf(_ => true, value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public void sync_result_sync_condition_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIf(_ => true, value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void sync_result_sync_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .TapIf(_ => false, value => spy.Fail(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void sync_result_sync_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericSomethingBroke()
            .TapIf(_ => true, value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => true, value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => true, value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => false, value => spy.FailAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIf(_ => true, value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(false), value => spy.Fail(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIf(_ => Task.FromResult(true), value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .TapIf(_ => Task.FromResult(false), value => spy.FailAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .TapIf(_ => Task.FromResult(true), value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => true, value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => true, value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => false, value => spy.Fail(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIf(_ => true, value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => true, value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => true, value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => false, value => spy.FailAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIf(_ => true, value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(false), value => spy.Fail(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIf(_ => Task.FromResult(true), value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(true), value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .TapIf(_ => Task.FromResult(false), value => spy.FailAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .TapIf(_ => Task.FromResult(true), value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }
}
