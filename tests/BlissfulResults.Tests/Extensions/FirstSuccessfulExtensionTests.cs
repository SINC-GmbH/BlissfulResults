using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     FirstSuccessful tries each link in order and returns the first success.
/// </summary>
public class FirstSuccessfulExtensionTests
{
    [Fact]
    public void Returns_the_first_successful_link()
    {
        var spy = new SideEffectSpy();

        var result = new[]
        {
            new Link<string>(() => Result.Fail<string>(TestFailures.SomethingBroke())),
            new Link<string>(() => Result.Ok("second")),
            new Link<string>(() =>
            {
                spy.Run();
                return Result.Ok("third");
            })
        }.FirstSuccessful();

        result.Value.Should().Be("second");
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void Collects_every_failure_when_no_link_succeeds()
    {
        var result = new[]
        {
            new Link<string>(() => Result.Fail<string>(TestFailures.SomethingBroke())),
            new Link<string>(() => Result.Fail<string>(TestFailures.SomethingElseBroke()))
        }.FirstSuccessful();

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke());
    }

    [Fact]
    public void Stops_early_when_the_continuation_condition_says_so()
    {
        var spy = new SideEffectSpy();

        var result = new[]
        {
            new Link<string>(
                () => Result.Fail<string>(TestFailures.SomethingBroke()),
                ContinuationCondition: _ => false),
            new Link<string>(() =>
            {
                spy.Run();
                return Result.Ok("second");
            })
        }.FirstSuccessful();

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
        spy.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void Carries_on_when_the_continuation_condition_allows_it()
    {
        var result = new[]
        {
            new Link<string>(
                () => Result.Fail<string>(TestFailures.SomethingBroke()),
                ContinuationCondition: failed => failed.HasErrorCode(TestFailures.BrokeCode)),
            new Link<string>(() => Result.Ok("second"))
        }.FirstSuccessful();

        result.Value.Should().Be("second");
    }

    [Fact]
    public void Fails_with_a_typed_failure_when_there_are_no_links()
    {
        var generic = Array
            .Empty<Link<string>>()
            .FirstSuccessful();
        var nonGeneric = Array
            .Empty<Link>()
            .FirstSuccessful();

        generic.IsFailure.Should().BeTrue();
        generic
            .HasErrorCode(ResultFailures.NoLinksProvidedErrorCode)
            .Should().BeTrue();
        generic
            .GetSeverity()
            .Should().Be(FailureSeverity.High);
        nonGeneric
            .HasErrorCode(ResultFailures.NoLinksProvidedErrorCode)
            .Should().BeTrue();
    }

    [Fact]
    public void The_no_links_failure_originates_at_the_consumers_call()
    {
        var origin = Array
            .Empty<Link>()
            .FirstSuccessful()
            .Failures[0]
            .Origin;

        origin.FilePath.Should().EndWith(nameof(FirstSuccessfulExtensionTests) + ".cs");
        origin.LineNumber.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task The_async_no_links_failure_originates_at_the_consumers_call()
    {
        var result = await Array
            .Empty<LinkAsync<string>>()
            .FirstSuccessful();

        result.Failures[0].Origin.FilePath.Should().EndWith(nameof(FirstSuccessfulExtensionTests) + ".cs");
    }

    [Fact]
    public void Works_on_non_generic_links()
    {
        var succeeding = new[]
        {
            new Link(() => Result.Fail(TestFailures.SomethingBroke())),
            new Link(Result.Ok)
        }.FirstSuccessful();
        var failing = new[] { new Link(() => Result.Fail(TestFailures.SomethingBroke())) }
            .FirstSuccessful();

        succeeding.IsSuccess.Should().BeTrue();
        failing.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Works_on_asynchronous_links()
    {
        var succeeding = await new[]
        {
            new LinkAsync<string>(() => Task.FromResult(Result.Fail<string>(TestFailures.SomethingBroke()))),
            new LinkAsync<string>(() => Task.FromResult(Result.Ok("second")))
        }.FirstSuccessful();

        var failing = await new[]
        {
            new LinkAsync<string>(() => Task.FromResult(Result.Fail<string>(TestFailures.SomethingBroke())))
        }.FirstSuccessful();

        var nonGeneric = await new[] { new LinkAsync(() => Task.FromResult(Result.Ok())) }
            .FirstSuccessful();

        var noLinks = await Array
            .Empty<LinkAsync<string>>()
            .FirstSuccessful();
        var noNonGenericLinks = await Array
            .Empty<LinkAsync>()
            .FirstSuccessful();

        succeeding.Value.Should().Be("second");
        failing.Failures.Should().Equal(TestFailures.SomethingBroke());
        nonGeneric.IsSuccess.Should().BeTrue();
        noLinks
            .HasErrorCode(ResultFailures.NoLinksProvidedErrorCode)
            .Should().BeTrue();
        noNonGenericLinks
            .HasErrorCode(ResultFailures.NoLinksProvidedErrorCode)
            .Should().BeTrue();
    }

    [Fact]
    public async Task Stops_early_on_an_asynchronous_link_too()
    {
        var spy = new SideEffectSpy();

        var result = await new[]
        {
            new LinkAsync<string>(
                () => Task.FromResult(Result.Fail<string>(TestFailures.SomethingBroke())),
                ContinuationCondition: _ => false),
            new LinkAsync<string>(() =>
            {
                spy.Run();
                return Task.FromResult(Result.Ok("second"));
            })
        }.FirstSuccessful();

        result.IsFailure.Should().BeTrue();
        spy.WasInvoked.Should().BeFalse();
    }
}
