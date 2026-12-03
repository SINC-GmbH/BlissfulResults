using AwesomeAssertions;

namespace BlissfulResults.Tests.Failures;

public class ErrorCodeTests
{
    [Fact]
    public void Compares_by_value()
        => new ErrorCode("ERR-1").Should().Be(new ErrorCode("ERR-1"));

    [Fact]
    public void Differs_when_the_value_differs()
        => new ErrorCode("ERR-1").Should().NotBe(new ErrorCode("err-1"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_an_empty_value(string value)
    {
        var creating = () => new ErrorCode(value);

        creating.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Renders_as_its_value()
        => new ErrorCode("ERR-1")
            .ToString()
            .Should().Be("ERR-1");

    [Fact]
    public void The_sentinels_differ_from_each_other()
        => ErrorCode.None.Should().NotBe(ErrorCode.Multiple);

    [Fact]
    public void A_code_with_the_same_text_is_not_the_multiple_sentinel()
        => new ErrorCode(ErrorCode.Multiple.Value).Should().NotBe(ErrorCode.Multiple);

    [Fact]
    public void A_derived_code_differs_from_a_plain_one_with_the_same_text()
        => new OrderErrorCode("ERR-1").Should().NotBe(new ErrorCode("ERR-1"));

    private sealed record OrderErrorCode(string Code) : ErrorCode(Code);
}
