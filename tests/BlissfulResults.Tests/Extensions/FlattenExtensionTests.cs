using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Flatten unwraps a nested result into a single one.
/// </summary>
public class FlattenExtensionTests
{
    [Fact]
    public void Unwraps_a_successful_inner_result()
        => Result
            .Ok(Result.Ok("value"))
            .Flatten().Value
            .Should().Be("value");

    [Fact]
    public void Unwraps_a_failed_inner_result()
    {
        var result = Result
            .Ok(Result.Fail<string>(TestFailures.SideEffectBroke()))
            .Flatten();

        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void Forwards_the_failures_of_the_outer_result()
    {
        var result = Result
            .Fail<Result<string>>(TestFailures.SomethingBroke())
            .Flatten();

        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Unwraps_a_nested_task()
    {
        var success = await Result
            .Ok(Task.FromResult(Result.Ok("value")))
            .Flatten();
        var outerFailed = await Result
            .Fail<Task<Result<string>>>(TestFailures.SomethingBroke())
            .Flatten();

        success.Value.Should().Be("value");
        outerFailed.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Unwraps_off_an_awaited_receiver()
    {
        var nested = await Task
            .FromResult(Result.Ok(Result.Ok("value")))
            .Flatten();
        var nestedTask = await Task
            .FromResult(Result.Ok(Task.FromResult(Result.Ok("value"))))
            .Flatten();

        nested.Value.Should().Be("value");
        nestedTask.Value.Should().Be("value");
    }
}
