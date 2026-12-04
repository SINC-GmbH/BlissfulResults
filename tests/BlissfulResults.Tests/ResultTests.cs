using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

using AwesomeAssertions;

namespace BlissfulResults.Tests;

public class ResultTests
{
    [Fact]
    public void A_successful_result_carries_no_failures()
    {
        var result = Result.Ok();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Failures.Should().BeEmpty();
    }

    [Fact]
    public void A_failed_result_carries_its_failure()
    {
        var failure = TestFailures.SomethingBroke();

        var result = Result.Fail(failure);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(failure);
    }

    [Fact]
    public void A_failed_result_cannot_be_built_from_an_empty_collection()
    {
        var failing = () => Result.Fail([]);

        failing
            .Should().Throw<ArgumentException>()
            .WithMessage("A failed result must carry at least one failure.*");
    }

    [Fact]
    public void A_generic_failed_result_cannot_be_built_from_an_empty_collection()
    {
        var failing = () => Result.Fail<string>([]);

        failing.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void A_failed_result_carries_every_listed_failure_in_order()
        => Result
            .Fail(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke())
            .Failures
            .Should().Equal(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke());

    [Fact]
    public void A_failed_result_rejects_a_null_among_the_listed_failures()
    {
        var failing = () => Result.Fail(TestFailures.SomethingBroke(), (Failure)null!);

        failing.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void A_successful_generic_result_carries_its_value()
    {
        var result = Result.Ok("value");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("value");
    }

    [Fact]
    public void The_value_of_a_failed_result_is_not_there_to_peek_at()
    {
        var result = Result.Fail<string>(TestFailures.SomethingBroke());

        var peeking = () => result.Value;

        peeking
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*has no value*something broke*");
    }

    [Fact]
    public void A_value_converts_to_a_successful_result()
    {
        Result<string> result = "value";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("value");
    }

    [Fact]
    public void A_failure_converts_to_a_failed_result()
    {
        Result<string> generic = TestFailures.SomethingBroke();
        Result nonGeneric = TestFailures.SomethingBroke();

        generic.IsFailure.Should().BeTrue();
        nonGeneric.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Dropping_the_value_keeps_the_track()
    {
        Result
            .Ok("value")
            .DropValue().IsSuccess
            .Should().BeTrue();
        Result
            .Fail<string>(TestFailures.SomethingBroke())
            .DropValue().IsFailure
            .Should().BeTrue();
    }

    [Fact]
    public void A_failed_result_re_shapes_to_another_value_type()
    {
        var reshaped = Result
            .Fail<string>(TestFailures.SomethingBroke())
            .Reshape<string, int>();

        reshaped.IsFailure.Should().BeTrue();
        reshaped.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void A_successful_result_refuses_to_re_shape()
    {
        var reshapingGeneric = () => Result
            .Ok("value")
            .Reshape<string, int>();
        var reshapingNonGeneric = () => Result
            .Ok()
            .Reshape<int>();

        reshapingGeneric
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*Use Map*");
        reshapingNonGeneric
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*Use Produce*");
    }

    [Fact]
    public void The_failures_cannot_be_changed_through_a_cast()
    {
        var result = Result.Fail<string>(TestFailures.SomethingBroke());
        var derived = result.Map(value => value.Length);

        result.Failures.Should().NotBeAssignableTo<Failure[]>();
        var overwrite = () => ((IList<Failure>)result.Failures)[0] = TestFailures.SomethingElseBroke();

        overwrite.Should().Throw<NotSupportedException>();
        derived.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void Try_turns_a_thrown_exception_into_a_failure()
    {
        var exception = new InvalidOperationException("boom");

        var result = Result.Try(
            (Action)(() => throw exception),
            thrown => FailureBuilder
                .For(new ErrorCode("ERR-500"), "Something threw")
                .WithException(thrown)
                .Build());

        result.IsFailure.Should().BeTrue();
        result.Failures
            .Single().Exception
            .Should().BeSameAs(exception);
        result.Failures
            .Single().ErrorCode
            .Should().Be(new ErrorCode("ERR-500"));
    }

    [Fact]
    public void Try_forwards_the_value_when_nothing_throws()
    {
        var result = Result.Try(() => "value", _ => TestFailures.SomethingBroke());

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("value");
    }

    [Fact]
    public async Task Try_works_asynchronously_too()
    {
        var failed = await Result.Try(
            () => Task.FromException(new InvalidOperationException("boom")),
            _ => TestFailures.SomethingBroke());
        var succeeded = await Result.Try(() => Task.FromResult("value"), _ => TestFailures.SomethingBroke());
        var failedGeneric = await Result.Try(
            () => Task.FromException<string>(new InvalidOperationException("boom")),
            _ => TestFailures.SomethingBroke());

        failed.IsFailure.Should().BeTrue();
        succeeded.Value.Should().Be("value");
        failedGeneric.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Try_lets_a_cancellation_through()
    {
        var action = () => Result.Try(
            (Action)(() => throw new OperationCanceledException()),
            _ => throw new InvalidOperationException("onException ran"));
        var function = () => Result.Try(
            (Func<string>)(() => throw new OperationCanceledException()),
            _ => throw new InvalidOperationException("onException ran"));

        action.Should().Throw<OperationCanceledException>();
        function.Should().Throw<OperationCanceledException>();
    }

    [Fact]
    public async Task Try_lets_an_asynchronous_cancellation_through()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        var operation = () => Result.Try(
            () => Task.Delay(Timeout.Infinite, cancelled.Token),
            _ => throw new InvalidOperationException("onException ran"));
        var function = () => Result.Try(
            () => Task.FromCanceled<string>(cancelled.Token),
            _ => throw new InvalidOperationException("onException ran"));

        await operation.Should().ThrowAsync<OperationCanceledException>();
        await function.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public void Merge_succeeds_when_every_result_succeeds()
        => Result
            .Merge(Result.Ok(), Result.Ok()).IsSuccess
            .Should().BeTrue();

    [Fact]
    public void Merge_collects_every_failure()
    {
        var merged = Result.Merge(
            Result.Ok(),
            Result.Fail(TestFailures.SomethingBroke()),
            Result.Fail(TestFailures.SomethingElseBroke()));

        merged.IsFailure.Should().BeTrue();
        merged.Failures.Should().Equal(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke());
    }

    [Fact]
    public void Merge_of_generic_results_collects_the_values()
    {
        var merged = Result.Merge([Result.Ok("a"), Result.Ok("b")]);

        merged.IsSuccess.Should().BeTrue();
        merged.Value.Should().Equal("a", "b");
    }

    [Fact]
    public void Merge_of_generic_results_collects_the_failures()
    {
        var merged = Result.Merge([Result.Ok("a"), Result.Fail<string>(TestFailures.SomethingBroke())]);

        merged.IsFailure.Should().BeTrue();
        merged.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public void Merge_of_generic_results_takes_them_as_separate_arguments()
    {
        var merged = Result.Merge(Result.Ok("a"), Result.Ok("b"));

        merged.IsSuccess.Should().BeTrue();
        merged.Value.Should().Equal("a", "b");
    }

    [Fact]
    public void A_success_renders_as_success()
        => Result
            .Ok()
            .ToString()
            .Should().Be("Success");

    [Fact]
    public void A_failure_renders_each_of_its_failures()
        => Result
            .Fail(
                FailureBuilder
                    .For(new ErrorCode("ERR-1"), "First broke")
                    .WithDetails("first detail")
                    .WithOrigin(FailureOrigin.Unknown)
                    .Build(),
                FailureBuilder
                    .For(new ErrorCode("ERR-2"), "Second broke")
                    .WithOrigin(FailureOrigin.Unknown)
                    .WithSeverity(FailureSeverity.Critical)
                    .Build())
            .ToString()
            .Should().Be(
                """
                Failure:
                ERR-1: First broke
                  Details: first detail
                  Severity: Normal
                ERR-2: Second broke
                  Severity: Critical
                """.ReplaceLineEndings());
}
