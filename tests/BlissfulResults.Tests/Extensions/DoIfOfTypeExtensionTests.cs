using AwesomeAssertions;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     A side effect that cannot fail runs only when the value is of the target type.
/// </summary>
public class DoIfOfTypeExtensionTests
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

        var result = Cat_().DoIfOfType<Animal, Cat>(_ => spy.Run());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeTrue();
    }

    [Fact]
    public void Is_skipped_when_the_value_is_of_another_type()
    {
        var spy = new SideEffectSpy();

        var result = Dog_().DoIfOfType<Animal, Cat>(_ => spy.Run());

        result.IsSuccess.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void Is_skipped_when_the_input_failed()
    {
        var spy = new SideEffectSpy();

        var result = Failed().DoIfOfType<Animal, Cat>(_ => spy.Run());

        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public async Task Runs_asynchronously_and_off_an_awaited_receiver()
    {
        var spy = new SideEffectSpy();

        var fromResult = await Cat_().DoIfOfType<Animal, Cat>(_ => spy.RunAsync());
        var fromTaskSync = await Task
            .FromResult(Cat_())
            .DoIfOfType<Animal, Cat>(_ => spy.Run());
        var fromTaskAsync = await Task
            .FromResult(Cat_())
            .DoIfOfType<Animal, Cat>(_ => spy.RunAsync());

        fromResult.IsSuccess.Should().BeTrue();
        fromTaskSync.IsSuccess.Should().BeTrue();
        fromTaskAsync.IsSuccess.Should().BeTrue();
        spy.Invocations.Should().Be(3);
    }

    [Fact]
    public async Task Skips_every_overload_when_the_value_is_of_another_type()
    {
        var spy = new SideEffectSpy();

        await Dog_().DoIfOfType<Animal, Cat>(_ => spy.RunAsync());
        await Task
            .FromResult(Dog_())
            .DoIfOfType<Animal, Cat>(_ => spy.Run());
        await Task
            .FromResult(Dog_())
            .DoIfOfType<Animal, Cat>(_ => spy.RunAsync());

        spy.WasInvoked.Should().BeFalse();
    }
}
