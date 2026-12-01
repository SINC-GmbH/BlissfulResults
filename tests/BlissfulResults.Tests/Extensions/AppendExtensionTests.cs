using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Append keeps the original value and adds the newly derived one, as a named tuple.
/// </summary>
public class AppendExtensionTests
{
    [Fact]
    public void Appends_a_plain_value()
    {
        var result = MockResults
            .GenericThatWorked()
            .Append(value => value.Length);

        result.Value.PassedThrough.Should().Be(MockResults.Value);
        result.Value.Produced.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public void Appends_the_value_of_a_successful_result()
    {
        var result = MockResults
            .GenericThatWorked()
            .Append(value => Result.Ok(value.Length));

        result.Value.PassedThrough.Should().Be(MockResults.Value);
        result.Value.Produced.Should().Be(MockResults.Value.Length);
    }

    [Fact]
    public void Fails_when_the_producing_function_fails()
    {
        var result = MockResults
            .GenericThatWorked()
            .Append(_ => Result.Fail<int>(TestFailures.SideEffectBroke()));

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void Forwards_a_failed_input_without_producing()
    {
        var plain = MockResults
            .GenericSomethingBroke()
            .Append((Func<string, int>)(_ => throw new InvalidOperationException("produced")));
        var mayFail = MockResults
            .GenericSomethingBroke()
            .Append((Func<string, Result<int>>)(_ => throw new InvalidOperationException("produced")));

        plain.Failures.Should().Equal(TestFailures.SomethingBroke());
        mayFail.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Appends_asynchronously()
    {
        var plainFromResult = await MockResults
            .GenericThatWorked()
            .Append(value => Task.FromResult(value.Length));
        var plainFromTask = await MockResults
            .AsyncGenericThatWorked()
            .Append(value => value.Length);
        var plainFromTaskAsync = await MockResults
            .AsyncGenericThatWorked()
            .Append(value => Task.FromResult(value.Length));
        var mayFailFromResult = await MockResults
            .GenericThatWorked()
            .Append(value => Task.FromResult(Result.Ok(value.Length)));
        var mayFailFromTask = await MockResults
            .AsyncGenericThatWorked()
            .Append(value => Result.Ok(value.Length));
        var mayFailFromTaskAsync = await MockResults
            .AsyncGenericThatWorked()
            .Append(value => Task.FromResult(Result.Ok(value.Length)));

        foreach (var result in new[]
                 {
                     plainFromResult, plainFromTask, plainFromTaskAsync,
                     mayFailFromResult, mayFailFromTask, mayFailFromTaskAsync
                 })
        {
            result.Value.PassedThrough.Should().Be(MockResults.Value);
            result.Value.Produced.Should().Be(MockResults.Value.Length);
        }
    }

    [Fact]
    public void Chains_into_a_growing_tuple()
    {
        var result = MockResults
            .GenericThatWorked()
            .Append(value => value.Length)
            .Append(pair => Result.Ok(pair.PassedThrough.ToUpperInvariant()));

        result.Value.PassedThrough.PassedThrough.Should().Be(MockResults.Value);
        result.Value.PassedThrough.Produced.Should().Be(MockResults.Value.Length);
        result.Value.Produced.Should().Be(MockResults.Value.ToUpperInvariant());
    }
}
