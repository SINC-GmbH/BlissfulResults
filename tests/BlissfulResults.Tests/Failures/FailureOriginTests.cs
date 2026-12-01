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
    public void Capture_without_an_assembly_yields_an_empty_name()
        => FailureOrigin
            .Capture(null).AssemblyName
            .Should().BeEmpty();
}

