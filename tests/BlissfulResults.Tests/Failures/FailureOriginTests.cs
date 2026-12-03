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
        => new FailureOrigin("Asm", "/src/File.cs", 42)
            .ToString()
            .Should().Be("Asm (/src/File.cs:42)");

    [Fact]
    public void Renders_file_and_line_alone_without_an_assembly()
        => new FailureOrigin(string.Empty, "/src/File.cs", 42)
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
            .BuildFailure()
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

