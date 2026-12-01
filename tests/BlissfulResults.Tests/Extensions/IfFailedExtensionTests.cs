using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     IfFailed observes a failure without swallowing it — and cannot rescue it.
/// </summary>
public class IfFailedExtensionTests
{
    [Fact]
    public void Runs_on_a_failed_result_and_forwards_it()
    {
        var seen = new List<Failure>();

        var result = MockResults
            .SomethingBroke()
            .IfFailed(seen.AddRange);

        result.IsFailure.Should().BeTrue();
        seen.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void Is_skipped_on_a_successful_result()
    {
        var spy = new SideEffectSpy();

        var result = MockResults
            .ThatWorked()
            .IfFailed(_ => spy.Run());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void Runs_on_a_failed_generic_result_and_forwards_it()
    {
        var seen = new List<Failure>();

        var result = MockResults
            .GenericSomethingBroke()
            .IfFailed(seen.AddRange);

        result.IsFailure.Should().BeTrue();
        seen.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void Forwards_the_value_of_a_successful_generic_result()
        => MockResults
            .GenericThatWorked()
            .IfFailed(_ => { }).Value
            .Should().Be(MockResults.Value);

    [Fact]
    public async Task Covers_the_asynchronous_overloads()
    {
        var spy = new SideEffectSpy();

        var nonGenericFromResult = await MockResults
            .SomethingBroke()
            .IfFailed(_ => spy.RunAsync());
        var nonGenericFromTaskSync = await MockResults
            .AsyncSomethingBroke()
            .IfFailed(_ => spy.Run());
        var nonGenericFromTaskAsync = await MockResults
            .AsyncSomethingBroke()
            .IfFailed(_ => spy.RunAsync());
        var genericFromResult = await MockResults
            .GenericSomethingBroke()
            .IfFailed(_ => spy.RunAsync());
        var genericFromTaskSync = await MockResults
            .AsyncGenericSomethingBroke()
            .IfFailed(_ => spy.Run());
        var genericFromTaskAsync = await MockResults
            .AsyncGenericSomethingBroke()
            .IfFailed(_ => spy.RunAsync());

        nonGenericFromResult.IsFailure.Should().BeTrue();
        nonGenericFromTaskSync.IsFailure.Should().BeTrue();
        nonGenericFromTaskAsync.IsFailure.Should().BeTrue();
        genericFromResult.IsFailure.Should().BeTrue();
        genericFromTaskSync.IsFailure.Should().BeTrue();
        genericFromTaskAsync.IsFailure.Should().BeTrue();
        spy.Invocations.Should().Be(6);
    }

    [Fact]
    public async Task Is_skipped_on_success_across_the_asynchronous_overloads()
    {
        var spy = new SideEffectSpy();

        await MockResults
            .AsyncThatWorked()
            .IfFailed(_ => spy.Run());
        await MockResults
            .AsyncThatWorked()
            .IfFailed(_ => spy.RunAsync());
        await MockResults
            .AsyncGenericThatWorked()
            .IfFailed(_ => spy.Run());
        await MockResults
            .AsyncGenericThatWorked()
            .IfFailed(_ => spy.RunAsync());

        spy.WasInvoked.Should().BeFalse();
    }
}
