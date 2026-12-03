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
        failure.Details.Should().Be("Second detail");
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
    public void Captures_the_trace_id_of_the_current_activity()
    {
        using var activity = new Activity("test")
            .SetIdFormat(ActivityIdFormat.W3C)
            .Start();

        var failure = FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .BuildFailure();

        failure.TraceId.Should().Be(activity.TraceId.ToHexString());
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
}
