using AwesomeAssertions;

namespace BlissfulResults.Tests;

/// <summary>
///     The accessors that read across the failures of a result.
/// </summary>
public sealed class ResultAccessorTests
{
    [Fact]
    public void Has_error_code_finds_the_code()
    {
        var result = Result.Fail(TestFailures.SomethingBroke());

        result
            .HasErrorCode(TestFailures.BrokeCode)
            .Should().BeTrue();
        result
            .HasErrorCode(new ErrorCode("nope"))
            .Should().BeFalse();
        Result
            .Ok()
            .HasErrorCode(TestFailures.BrokeCode)
            .Should().BeFalse();
    }

    [Fact]
    public void Find_failure_returns_the_matching_failure()
    {
        var result = Result.Fail(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke());

        result
            .FindFailure(TestFailures.OtherCode)
            .Should().Be(TestFailures.SomethingElseBroke());
        result
            .FindFailure(new ErrorCode("nope"))
            .Should().BeNull();
    }

    [Fact]
    public void Has_failure_takes_a_predicate()
    {
        var result = Result.Fail(TestFailures.SomethingBroke("very specific"));

        result
            .HasFailure(failure => failure.Details?.Contains("specific") == true)
            .Should().BeTrue();
        result
            .HasFailure(failure => failure.Severity == FailureSeverity.Critical)
            .Should().BeFalse();
    }

    [Fact]
    public void Get_error_code_reports_the_single_code()
        => Result
            .Fail(TestFailures.SomethingBroke())
            .GetErrorCode()
            .Should().Be(TestFailures.BrokeCode);

    [Fact]
    public void Get_error_code_reports_the_sentinel_when_the_failures_disagree()
        => Result
            .Fail(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke())
            .GetErrorCode()
            .Should().Be(ErrorCode.Multiple);

    [Fact]
    public void Get_error_code_of_a_success_is_none()
        => Result
            .Ok()
            .GetErrorCode()
            .Should().Be(ErrorCode.None);

    [Fact]
    public void Get_title_reports_the_single_title()
        => Result
            .Fail(TestFailures.SomethingBroke("first"), TestFailures.SomethingBroke("second"))
            .GetTitle()
            .Should().Be("Something broke");

    [Fact]
    public void Get_title_reports_multiple_failures_when_the_titles_disagree()
        => Result
            .Fail(TestFailures.SomethingBroke(), TestFailures.SomethingElseBroke())
            .GetTitle()
            .Should().Be("Multiple failures");

    [Fact]
    public void Get_title_of_a_success_is_null()
        => Result
            .Ok()
            .GetTitle()
            .Should().BeNull();

    [Fact]
    public void Get_trace_id_reports_the_single_trace_id()
        => Result
            .Fail(
                FailureBuilder
                    .For(new ErrorCode("ERR-1"), "One")
                    .WithTraceId("trace-1")
                    .Build(),
                FailureBuilder
                    .For(new ErrorCode("ERR-2"), "Two")
                    .WithTraceId("trace-1")
                    .Build(),
                FailureBuilder
                    .For(new ErrorCode("ERR-3"), "Three")
                    .Build())
            .GetTraceId()
            .Should().Be("trace-1");

    [Fact]
    public void Get_trace_id_is_null_when_the_trace_ids_disagree()
        => Result
            .Fail(
                FailureBuilder
                    .For(new ErrorCode("ERR-1"), "One")
                    .WithTraceId("trace-1")
                    .Build(),
                FailureBuilder
                    .For(new ErrorCode("ERR-2"), "Two")
                    .WithTraceId("trace-2")
                    .Build())
            .GetTraceId()
            .Should().BeNull();

    [Fact]
    public void Get_trace_id_is_null_when_no_failure_carries_one()
    {
        Result
            .Fail(TestFailures.SomethingBroke())
            .GetTraceId()
            .Should().BeNull();
        Result
            .Ok()
            .GetTraceId()
            .Should().BeNull();
    }

    [Fact]
    public void Get_details_reports_the_single_details()
        => Result
            .Fail(TestFailures.SomethingBroke("the detail"))
            .GetDetails()
            .Should().Be("the detail");

    [Fact]
    public void Get_details_lists_several_details()
    {
        var details = Result
            .Fail(TestFailures.SomethingBroke("first"), TestFailures.SomethingElseBroke("second"))
            .GetDetails();

        details.Should().Contain("There were multiple failures");
        details.Should().Contain("- first");
        details.Should().Contain("- second");
    }

    [Fact]
    public void Get_details_breaks_every_line_with_the_platform_line_ending()
        => Result
            .Fail(TestFailures.SomethingBroke("first"), TestFailures.SomethingElseBroke("second"))
            .GetDetails()
            .Should().Be(string.Join(
                Environment.NewLine,
                "There were multiple failures with the following details:",
                "   - first",
                "   - second"));

    [Fact]
    public void Get_details_of_a_success_is_null()
        => Result
            .Ok()
            .GetDetails()
            .Should().BeNull();

    [Fact]
    public void Get_details_is_null_when_no_failure_has_any()
        => Result
            .Fail(
                FailureBuilder
                    .For(new ErrorCode("ERR-1"), "Broke")
                    .Build())
            .GetDetails()
            .Should().BeNull();

    [Fact]
    public void Get_severity_reports_the_worst_failure()
    {
        var result = Result.Fail(
            FailureBuilder
                .For(new ErrorCode("ERR-1"), "One")
                .WithSeverity(FailureSeverity.Low)
                .Build(),
            FailureBuilder
                .For(new ErrorCode("ERR-2"), "Two")
                .WithSeverity(FailureSeverity.High)
                .Build());

        result
            .GetSeverity()
            .Should().Be(FailureSeverity.High);
    }

    [Fact]
    public void Get_severity_of_a_success_is_unspecified()
        => Result
            .Ok()
            .GetSeverity()
            .Should().Be(FailureSeverity.Unspecified);

    [Fact]
    public void Get_exception_returns_the_single_exception()
    {
        var exception = new InvalidOperationException("boom");
        var result = Result.Fail(
            FailureBuilder
                .For(new ErrorCode("ERR-500"), "Something threw")
                .WithException(exception)
                .Build());

        result
            .GetException()
            .Should().BeSameAs(exception);
    }

    [Fact]
    public void Get_exception_aggregates_several_exceptions()
    {
        var result = Result.Fail(
            FailureBuilder
                .For(new ErrorCode("ERR-500"), "Something threw")
                .WithException(new InvalidOperationException("one"))
                .Build(),
            FailureBuilder
                .For(new ErrorCode("ERR-500"), "Something threw")
                .WithException(new InvalidOperationException("two"))
                .Build());

        result
            .GetException()
            .Should().BeOfType<AggregateException>()
            .Which.InnerExceptions
            .Should().HaveCount(2);
    }

    [Fact]
    public void Get_exception_returns_nothing_when_no_failure_carries_one()
    {
        Result
            .Fail(TestFailures.SomethingBroke())
            .GetException()
            .Should().BeNull();
        Result
            .Ok()
            .GetException()
            .Should().BeNull();
    }
}
