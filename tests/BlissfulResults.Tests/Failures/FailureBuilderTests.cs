using AwesomeAssertions;
using System.Diagnostics;

namespace BlissfulResults.Tests.Failures;

public class FailureBuilderTests
{
    [Fact]
    public void Setting_a_property_twice_keeps_the_second_value()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "First")
            .WithTitle("Second")
            .WithDetails("First detail")
            .WithDetails("Second detail")
            .BuildFailure();

        failure.Title.Should().Be("Second");
        failure.Detail.Should().Be("Second detail");
    }

    [Fact]
    public void Captures_the_origin_of_the_calling_code()
    {
        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        failure.Origin.AssemblyName.Should().Be(typeof(FailureBuilderTests).Assembly.GetName().Name);
        failure.Origin.FilePath.Should().EndWith("FailureBuilderTests.cs");
        failure.Origin.LineNumber.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Captures_the_current_activity_as_the_trace_id()
    {
        using var activity = new Activity("test").Start();

        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        failure.TraceId.Should().Be(activity.Id);
    }

    [Fact]
    public void For_exception_takes_the_message_as_the_title()
    {
        var exception = new InvalidOperationException("boom");

        var failure = FailureBuilder
            .ForException(new ErrorCode("ERR-1"), exception)
            .BuildFailure();

        failure.Title.Should().Be("boom");
        failure.Exception.Should().BeSameAs(exception);
    }

    [Fact]
    public void For_exception_accepts_an_explicit_title()
    {
        var failure = FailureBuilder
            .ForException(new ErrorCode("ERR-1"), new InvalidOperationException("boom"), "Could not save")
            .BuildFailure();

        failure.Title.Should().Be("Could not save");
    }

    [Fact]
    public void Builds_a_failed_result()
    {
        FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildResult().IsFailure
            .Should().BeTrue();
        FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildResult<string>().IsFailure
            .Should().BeTrue();
    }

    [Fact]
    public void One_call_shortcut_builds_the_same_failure()
    {
        var failure = FailureBuilder.BuildFailure(new ErrorCode("ERR-1"), "Title", "Detail");

        failure.ErrorCode.Should().Be(new ErrorCode("ERR-1"));
        failure.Title.Should().Be("Title");
        failure.Detail.Should().Be("Detail");
        failure.Origin.AssemblyName.Should().Be(typeof(FailureBuilderTests).Assembly.GetName().Name);
    }
}
