using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Extensions;

/// <summary>
///     The conversions for an awaited receiver.
/// </summary>
public class ConversionExtensionTests
{
    [Fact]
    public async Task Drops_the_value_of_an_awaited_result()
    {
        var fromSuccess = await MockResults
            .AsyncGenericThatWorked()
            .DropValue();
        var fromFailure = await MockResults
            .AsyncGenericSomethingBroke()
            .DropValue();

        fromSuccess.IsSuccess.Should().BeTrue();
        fromFailure.Failures.Should().Equal(TestFailures.SomethingBroke());
    }

    [Fact]
    public async Task Re_shapes_an_awaited_failed_result()
    {
        var result = await MockResults
            .AsyncGenericSomethingBroke()
            .Reshape<string, int>();

        result.IsFailure.Should().BeTrue();
        result.Failures.Should().Equal(TestFailures.SomethingBroke());
    }
}
