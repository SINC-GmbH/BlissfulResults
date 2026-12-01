using BlissfulResults.CanThrow;

using AwesomeAssertions;

namespace BlissfulResults.Tests.Failures;

public class AggregatorTests
{
    [Fact]
    public void Single_or_default_returns_nothing_when_there_is_nothing()
        => Aggregators
            .SingleOrDefault<string>("nope")([])
            .Should().BeNull();

    [Fact]
    public void Single_or_default_returns_the_only_value()
        => Aggregators
            .SingleOrDefault<string>("nope")(["one"])
            .Should().Be("one");

    [Fact]
    public void Single_or_default_returns_the_value_several_failures_agree_on()
        => Aggregators
            .SingleOrDefault<string>("nope")(["one", "one"])
            .Should().Be("one");

    [Fact]
    public void Single_or_default_throws_when_failures_disagree()
    {
        var aggregate = () => Aggregators.SingleOrDefault<string>("ambiguous")(["one", "two"]);

        aggregate
            .Should().Throw<InvalidOperationException>()
            .WithMessage("ambiguous");
    }

    [Fact]
    public void Max_or_default_returns_the_default_when_there_is_nothing()
        => Aggregators
            .MaxOrDefault<int>()([])
            .Should().Be(0);

    [Fact]
    public void Max_or_default_returns_the_largest_value()
        => Aggregators
            .MaxOrDefault<int>()([1, 7, 3])
            .Should().Be(7);

    [Fact]
    public void Concat_flattens_the_collections()
        => Aggregators
            .Concat<string>()([["a", "b"], ["c"]])
            .Should().Equal("a", "b", "c");
}

