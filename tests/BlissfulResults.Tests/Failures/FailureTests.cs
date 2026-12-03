using AwesomeAssertions;

namespace BlissfulResults.Tests.Failures;

public class FailureTests
{
    [Fact]
    public void Carries_every_known_property()
    {
        var exception = new InvalidOperationException("boom");

        var failure = FailureBuilder
            .For(new ErrorCode("ERR-42"), "Title")
            .WithDetails("Detail")
            .WithSeverity(FailureSeverity.Critical)
            .WithTraceId("trace-1")
            .WithException(exception)
            .BuildFailure();

        failure.ErrorCode.Should().Be(new ErrorCode("ERR-42"));
        failure.Title.Should().Be("Title");
        failure.Details.Should().Be("Detail");
        failure.Severity.Should().Be(FailureSeverity.Critical);
        failure.TraceId.Should().Be("trace-1");
        failure.Exception.Should().BeSameAs(exception);
    }

    [Fact]
    public void Defaults_are_the_opinionated_ones()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        failure.Details.Should().BeNull();
        failure.Severity.Should().Be(FailureSeverity.Normal);
        failure.Exception.Should().BeNull();
    }

    [Fact]
    public void Compares_by_value()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithDetails("Detail")
            .BuildFailure();
        var other = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithDetails("Detail")
            .BuildFailure();

        one.Should().Be(other);
        one
            .GetHashCode()
            .Should().Be(other.GetHashCode());
    }

    [Fact]
    public void Ignores_the_trace_id()
    {
        var expected = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();
        var duringARequest = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithTraceId("trace-1")
            .BuildFailure();

        duringARequest.Should().Be(expected);
        duringARequest
            .GetHashCode()
            .Should().Be(expected.GetHashCode());
    }

    [Fact]
    public void Differs_when_a_known_property_differs()
    {
        var one = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();
        var other = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithSeverity(FailureSeverity.High)
            .BuildFailure();

        one.Should().NotBe(other);
    }

    [Fact]
    public void Renders_every_known_property_for_diagnostics()
        => FailureBuilder
            .For(new ErrorCode("ERR-42"), "Title")
            .WithDetails("Detail")
            .WithSeverity(FailureSeverity.High)
            .WithTraceId("trace-1")
            .WithOrigin(new FailureOrigin("Asm", "/src/File.cs", 42))
            .WithException(new InvalidOperationException("boom"))
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-42: Title
                  Details: Detail
                  Severity: High
                  TraceId: trace-1
                  Origin: Asm (/src/File.cs:42)
                  Exception: System.InvalidOperationException: boom
                """.ReplaceLineEndings());

    [Fact]
    public void Leaves_out_what_it_does_not_carry()
        => FailureBuilder
            .For(new ErrorCode("ERR-42"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                ERR-42: Title
                  Severity: Normal
                """.ReplaceLineEndings());

    [Fact]
    public void Renders_the_type_of_a_derived_error_code()
        => FailureBuilder
            .For(new OrderErrorCode("ORD-1"), "Title")
            .WithOrigin(FailureOrigin.Unknown)
            .BuildFailure()
            .ToString()
            .Should().Be(
                """
                OrderErrorCode ORD-1: Title
                  Severity: Normal
                """.ReplaceLineEndings());

    private sealed record OrderErrorCode(string Code) : ErrorCode(Code);
}
