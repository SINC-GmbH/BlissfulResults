using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     Ensure fails a successful result whose value does not satisfy the condition.
/// </summary>
public class EnsureExtensionTests
{
    [Fact]
    public void Forwards_the_input_when_the_condition_holds()
        => MockResults
            .GenericThatWorked()
            .Ensure(value => value.Length > 0, _ => TestFailures.SideEffectBroke())
            .Value
            .Should().Be(MockResults.Value);

    [Fact]
    public void Fails_when_the_condition_does_not_hold()
    {
        var result = MockResults
            .GenericThatWorked()
            .Ensure(_ => false, value => TestFailures.SideEffectBroke($"'{value}' did not pass"));

        result.IsFailure.Should().BeTrue();
        result.Failures
            .Single().Details
            .Should().Be($"'{MockResults.Value}' did not pass");
    }

    [Fact]
    public void Neither_condition_nor_failure_factory_run_on_a_failed_input()
    {
        var result = MockResults
            .GenericSomethingBroke()
            .Ensure(
                (Func<string, bool>)(_ => throw new InvalidOperationException("condition ran")),
                _ => throw new InvalidOperationException("factory ran"));

        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Works_with_an_async_condition()
    {
        var passed = await MockResults
            .GenericThatWorked()
            .Ensure(_ => Task.FromResult(true), _ => TestFailures.SideEffectBroke());
        var failed = await MockResults
            .GenericThatWorked()
            .Ensure(_ => Task.FromResult(false), _ => TestFailures.SideEffectBroke());

        passed.IsSuccess.Should().BeTrue();
        failed.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task Works_with_an_awaited_receiver()
    {
        var syncCondition = await MockResults
            .AsyncGenericThatWorked()
            .Ensure(_ => false, _ => TestFailures.SideEffectBroke());
        var asyncCondition = await MockResults
            .AsyncGenericThatWorked()
            .Ensure(_ => Task.FromResult(false), _ => TestFailures.SideEffectBroke());

        syncCondition.IsFailure.Should().BeTrue();
        asyncCondition.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Ensure_not_null_narrows_the_type()
    {
        Result<string?> input = Result.Ok<string?>("value");

        Result<string> narrowed = input.EnsureNotNull(() => TestFailures.SideEffectBroke());

        narrowed.Value.Should().Be("value");
    }

    [Fact]
    public void Ensure_not_null_fails_on_null()
    {
        var result = Result
            .Ok<string?>(null)
            .EnsureNotNull(() => TestFailures.SideEffectBroke());

        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public async Task Ensure_not_null_works_with_an_awaited_receiver()
    {
        var result = await Task
            .FromResult(Result.Ok<string?>(null))
            .EnsureNotNull(() => TestFailures.SideEffectBroke());

        result.IsFailure.Should().BeTrue();
    }

    private abstract record Animal;

    private sealed record Cat(string Name) : Animal;

    private sealed record Dog(string Name) : Animal;

    [Fact]
    public void Ensure_of_type_narrows_the_value()
    {
        Result<Animal> input = Result.Ok<Animal>(new Cat("Mimi"));

        var narrowed = input.EnsureOfType<Animal, Cat>(_ => TestFailures.SideEffectBroke());

        narrowed.Value.Name.Should().Be("Mimi");
    }

    [Fact]
    public void Ensure_of_type_fails_on_another_type()
    {
        Result<Animal> input = Result.Ok<Animal>(new Dog("Rex"));

        var result = input.EnsureOfType<Animal, Cat>(
            animal => TestFailures.SideEffectBroke($"{animal} is no cat"));

        result.IsFailure.Should().BeTrue();
        result.Failures
            .Single().Details
            .Should().Contain("is no cat");
    }

    [Fact]
    public async Task Ensure_of_type_works_with_an_awaited_receiver()
    {
        var result = await Task
            .FromResult(Result.Ok<Animal>(new Dog("Rex")))
            .EnsureOfType<Animal, Cat>(_ => TestFailures.SideEffectBroke());

        result.IsFailure.Should().BeTrue();
    }
}
