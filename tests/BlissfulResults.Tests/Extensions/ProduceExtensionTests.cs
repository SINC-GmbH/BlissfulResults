using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Produce attaches a value to a non-generic result.
/// </summary>
public class ProduceExtensionTests
{
    [Fact]
    public void Attaches_the_value_of_a_factory()
        => MockResults
            .ThatWorked()
            .Produce(() => "value").Value
            .Should().Be("value");

    [Fact]
    public async Task Attaches_the_value_of_an_asynchronous_factory()
        => (await MockResults
            .ThatWorked()
            .Produce(() => Task.FromResult("value")))
            .Value.Should().Be("value");

    [Fact]
    public void Forwards_a_failed_input()
    {
        var result = MockResults
            .SomethingBroke()
            .Produce(() => "value");

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void Does_not_invoke_the_factory_on_a_failed_input()
    {
        var result = MockResults
            .SomethingBroke()
            .Produce((Func<string>)(() => throw new InvalidOperationException("produced")));

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task Does_not_invoke_the_asynchronous_factory_on_a_failed_input()
    {
        var invoked = false;

        var result = await MockResults
            .SomethingBroke()
            .Produce(() =>
            {
                invoked = true;
                return Task.FromResult("value");
            });

        invoked.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task Works_off_an_awaited_receiver()
    {
        (await MockResults
            .AsyncThatWorked()
            .Produce(() => "value")).Value.Should().Be("value");
        (await MockResults
            .AsyncThatWorked()
            .Produce(() => Task.FromResult("value")))
            .Value.Should().Be("value");
        (await MockResults
            .AsyncSomethingBroke()
            .Produce(() => "value")).IsFailure.Should().BeTrue();
    }
}
