using AwesomeAssertions;

namespace BlissfulResults.Tests.Failures;

public class FailureOriginTests
{
    [Fact]
    public void Unknown_renders_as_the_empty_assembly()
        => FailureOrigin.Unknown
            .ToString()
            .Should().BeEmpty();

    [Fact]
    public void Renders_assembly_file_and_line()
        => FailureOrigin
            .Capture(typeof(FailureOriginTests).Assembly, "/src/File.cs", 42)
            .ToString()
            .Should().Be("BlissfulResults.Tests (/src/File.cs:42)");

    [Fact]
    public void Renders_file_and_line_alone_without_an_assembly()
        => FailureOrigin
            .Capture(null, "/src/File.cs", 42)
            .ToString()
            .Should().Be("/src/File.cs:42");

    [Fact]
    public void The_default_origin_behaves_like_unknown()
    {
        var origin = default(FailureOrigin);

        origin.AssemblyName.Should().BeEmpty();
        origin.FilePath.Should().BeEmpty();
        origin
            .ToString()
            .Should().BeEmpty();
        origin.Should().Be(FailureOrigin.Unknown);
        origin
            .GetHashCode()
            .Should().Be(FailureOrigin.Unknown.GetHashCode());
    }

    [Fact]
    public void A_failure_with_the_default_origin_renders()
        => FailureBuilder
            .For(new ErrorCode("ERR-1"), "Title")
            .WithOrigin(default)
            .Build()
            .ToString()
            .Should().Be(
                """
                ERR-1: Title
                  Severity: Normal
                """.ReplaceLineEndings());

    [Fact]
    public void Capture_without_an_assembly_yields_an_empty_name()
        => FailureOrigin
            .Capture(null).AssemblyName
            .Should().BeEmpty();
}

