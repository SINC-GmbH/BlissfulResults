using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A may-fail side effect runs on the success track only, and its failure fails the chain.
/// </summary>
public class TapExtensionTests
{
    [Fact]
    public void sync_result_sync_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .Tap(value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public void sync_result_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericThatWorked()
            .Tap(value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void sync_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .GenericSomethingBroke()
            .Tap(value => spy.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task sync_result_async_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .Tap(value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task sync_result_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericThatWorked()
            .Tap(value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task sync_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .GenericSomethingBroke()
            .Tap(value => spy.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_sync_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Tap(value => spy.Succeed(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Tap(value => spy.Fail(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Tap(value => spy.Succeed(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task async_result_async_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Tap(value => spy.SucceedAsync(value));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        spy.LastValue.Should().Be(MockResults.Value);
    }

    [Fact]
    public async Task async_result_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericThatWorked()
            .Tap(value => spy.FailAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task async_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Tap(value => spy.SucceedAsync(value));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void non_generic_sync_result_sync_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .ThatWorked()
            .Tap(() => spy.Succeed("no value"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void non_generic_sync_result_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .ThatWorked()
            .Tap(() => spy.Fail("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void non_generic_sync_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .SomethingBroke()
            .Tap(() => spy.Succeed("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_sync_result_async_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .ThatWorked()
            .Tap(() => spy.SucceedAsync("no value"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_sync_result_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .ThatWorked()
            .Tap(() => spy.FailAsync("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_sync_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .SomethingBroke()
            .Tap(() => spy.SucceedAsync("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_async_result_sync_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Tap(() => spy.Succeed("no value"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_async_result_sync_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Tap(() => spy.Fail("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_async_result_sync_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncSomethingBroke()
            .Tap(() => spy.Succeed("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task non_generic_async_result_async_side_effect_forwards_the_input_when_the_side_effect_succeeds()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Tap(() => spy.SucceedAsync("no value"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public async Task non_generic_async_result_async_side_effect_fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncThatWorked()
            .Tap(() => spy.FailAsync("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task non_generic_async_result_async_side_effect_is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = await MockResults
            .AsyncSomethingBroke()
            .Tap(() => spy.SucceedAsync("no value"));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }
}
