using AwesomeAssertions;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A side effect that cannot fail runs only when the condition on the value holds.
/// </summary>
public class DoIfExtensionTests
{
    [Fact]
    public void sync_result_sync_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .DoIf(_ => true, value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public void sync_result_sync_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .DoIf(_ => false, value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void sync_result_sync_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericSomethingBroke()
            .DoIf(_ => true, value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => true, value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => false, value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_sync_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .DoIf(_ => true, value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => Task.FromResult(true), value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => Task.FromResult(false), value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .DoIf(_ => Task.FromResult(true), value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => Task.FromResult(true), value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .DoIf(_ => Task.FromResult(false), value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .DoIf(_ => Task.FromResult(true), value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => true, value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => false, value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .DoIf(_ => true, value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => true, value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => false, value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .DoIf(_ => true, value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => Task.FromResult(true), value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => Task.FromResult(false), value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .DoIf(_ => Task.FromResult(true), value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_runs_when_the_condition_holds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => Task.FromResult(true), value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_is_skipped_when_the_condition_does_not_hold()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .DoIf(_ => Task.FromResult(false), value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_condition_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .DoIf(_ => Task.FromResult(true), value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }
}
