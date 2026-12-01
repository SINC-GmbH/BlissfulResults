using AwesomeAssertions;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A may-fail side effect runs only when the value is of the target type.
/// </summary>
public class TapIfOfTypeExtensionTests
{
    private abstract record Animal;

    private sealed record Cat : Animal;

    private sealed record Dog : Animal;

    private static Result<Animal> Cat_() => Result.Ok<Animal>(new Cat());

    private static Result<Animal> Dog_() => Result.Ok<Animal>(new Dog());

    private static Result<Animal> Failed() => Result.Fail<Animal>(TestFailures.SomethingBroke());

    [Fact]
    public void Runs_when_the_value_is_of_the_target_type()
    {
        var spy = new SideEffectSpy();

        var result = Cat_().TapIfOfType<Animal, Cat>(_ => spy.Succeed("cat"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void Fails_when_the_side_effect_fails()
    {
        var spy = new SideEffectSpy();

        var result = Cat_().TapIfOfType<Animal, Cat>(_ => spy.Fail("cat"));

        result.Failures.Should().Equal(TestFailures.SideEffectBroke());
    }

    [Fact]
    public void Is_skipped_when_the_value_is_of_another_type()
    {
        var spy = new SideEffectSpy();

        var result = Dog_().TapIfOfType<Animal, Cat>(_ => spy.Fail("dog"));

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void Is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = Failed().TapIfOfType<Animal, Cat>(_ => spy.Fail("cat"));

        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task Covers_the_asynchronous_overloads()
    {
        var spy = new SideEffectSpy();

        var fromResult = await Cat_().TapIfOfType<Animal, Cat>(_ => spy.SucceedAsync("cat"));
        var fromTaskSync = await Task
            .FromResult(Cat_())
            .TapIfOfType<Animal, Cat>(_ => spy.Succeed("cat"));
        var fromTaskAsync = await Task
            .FromResult(Cat_())
            .TapIfOfType<Animal, Cat>(_ => spy.SucceedAsync("cat"));
        var failing = await Task
            .FromResult(Cat_())
            .TapIfOfType<Animal, Cat>(_ => spy.FailAsync("cat"));

        fromResult.IsSuccess.Should().BeTrue();
        fromTaskSync.IsSuccess.Should().BeTrue();
        fromTaskAsync.IsSuccess.Should().BeTrue();
        failing.Failures.Should().Equal(TestFailures.SideEffectBroke());
        spy.Invocations.Should().Be(4);
    }
}
