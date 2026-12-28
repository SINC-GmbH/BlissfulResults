using AwesomeAssertions;

namespace BlissfulResults.Tests.Laws;

internal static class SameResultAssertions
{
    /// <summary>
    ///     Asserts equal results that carry the very same failures. Equality alone would accept a
    ///     failure that was rebuilt on the way, because it ignores the trace id and the origin.
    /// </summary>
    internal static void ShouldBeSameAs(this ResultBase actual, ResultBase expected, string because = "")
    {
        actual.Failures.Should().Equal(expected.Failures, ReferenceEquals, because);
        actual.Equals(expected).Should().BeTrue(because);
    }
}
