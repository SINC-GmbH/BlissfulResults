using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Map converts the value of a successful result and forwards the failures of a failed one.
/// </summary>
public class MapExtensionTests
{
    [Fact]
    public void Maps_the_value()
        => MockResults
            .GenericThatWorked()
            .Map(value => value.Length)
            .Value
            .Should().Be(MockResults.Value.Length);

    [Fact]
    public void Forwards_the_failures_and_does_not_map()
    {
        var result = MockResults
            .GenericSomethingBroke()
            .Map((Func<string, int>)(_ => throw new InvalidOperationException("mapped")));

        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Maps_with_an_async_delegate()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Map(value => Task.FromResult(value.Length));

        result.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task Maps_off_an_awaited_receiver()
    {
        var sync = await MockResults
            .AsyncGenericThatWorked()
            .Map(value => value.Length);
        var async = await MockResults
            .AsyncGenericThatWorked()
            .Map(value => Task.FromResult(value.Length));

        sync.Value.Should().Be(MockResults.Value.Length);
        async.Value.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public async Task Forwards_the_failures_across_every_async_overload()
    {
        var fromResult = await MockResults
            .GenericSomethingBroke()
            .Map((Func<string, Task<int>>)(_ => throw new InvalidOperationException("mapped")));
        var fromTaskSync = await MockResults
            .AsyncGenericSomethingBroke()
            .Map((Func<string, int>)(_ => throw new InvalidOperationException("mapped")));
        var fromTaskAsync = await MockResults
            .AsyncGenericSomethingBroke()
            .Map((Func<string, Task<int>>)(_ => throw new InvalidOperationException("mapped")));

        fromResult.IsFailure.Should().BeTrue();
        fromTaskSync.IsFailure.Should().BeTrue();
        fromTaskAsync.IsFailure.Should().BeTrue();
    }
}
