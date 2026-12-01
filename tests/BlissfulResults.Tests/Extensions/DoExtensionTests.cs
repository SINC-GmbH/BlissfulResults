using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A side effect that cannot fail runs on the success track and never changes the result.
/// </summary>
public class DoExtensionTests
{
    [Fact]
    public void sync_result_sync_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .Do(value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public void sync_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericSomethingBroke()
            .Do(value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .Do(value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .Do(value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Do(value => spy.Run(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Do(value => spy.Run(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Do(value => spy.RunAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Do(value => spy.RunAsync(value));

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void non_generic_sync_result_sync_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .ThatWorked()
            .Do(() => spy.Run());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void non_generic_sync_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .SomethingBroke()
            .Do(() => spy.Run());

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_sync_result_async_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .ThatWorked()
            .Do(() => spy.RunAsync());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_sync_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .SomethingBroke()
            .Do(() => spy.RunAsync());

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_async_result_sync_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Do(() => spy.Run());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_async_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncSomethingBroke()
            .Do(() => spy.Run());

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_async_result_async_side_effect_runs_and_forwards_the_input()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Do(() => spy.RunAsync());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_async_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncSomethingBroke()
            .Do(() => spy.RunAsync());

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }
}
