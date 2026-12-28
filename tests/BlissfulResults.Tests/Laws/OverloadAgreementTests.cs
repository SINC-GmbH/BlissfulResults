using AwesomeAssertions;
using BlissfulResults.Extensions;
using FsCheck;
using FsCheck.Fluent;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     Every asynchronous overload does what its synchronous counterpart does: the same result, from the
///     same delegates, called with the same arguments in the same order.
/// </summary>
/// <remarks>
///     <c>FirstSuccessful</c> is left out until its api is stable.
/// </remarks>
public sealed class OverloadAgreementTests
{
    [Theory]
    [MemberData(nameof(OverloadFamilies.Append), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Bind), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Choose), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Do), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.DoIf), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.DoIfOfType), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Conversion), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Ensure), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Flatten), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.IfFailed), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Map), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Match), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Produce), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.Tap), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIf), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIfElse), MemberType = typeof(OverloadFamilies))]
    [MemberData(nameof(OverloadFamilies.TapIfOfType), MemberType = typeof(OverloadFamilies))]
    public void Asynchronous_overloads_agree_with_the_synchronous_one(OverloadFamily family)
        => Prop
            .ForAll(Arbitraries.Scripts(), script => Agree(family, script))
            .Check(Config.QuickThrowOnFailure.WithQuietOnSuccess(true));

    [Fact]
    public void Every_overload_is_in_a_family()
    {
        var covered = OverloadFamilies
            .CheckedBy(GetType(), nameof(Asynchronous_overloads_agree_with_the_synchronous_one))
            .SelectMany(family => family.All)
            .Select(overload => Overloads.GetIdentity(overload.Method))
            .ToArray();

        Overloads
            .All()
            .Where(method => method.DeclaringType!.Namespace == typeof(BindExtensions).Namespace)
            .Where(method => method.Name != nameof(FirstSuccessfulExtensions.FirstSuccessful))
            .Where(method => !covered.Contains(Overloads.GetIdentity(method)))
            .Select(Overloads.GetSignature)
            .Should().BeEmpty("every overload must agree with its counterparts");
        covered.Should().OnlyHaveUniqueItems("each overload belongs to one family");
    }

    private static async Task Agree(OverloadFamily family, Script script)
    {
        var expectedRun = new Scenario(script);
        var expected = await family.Synchronous.Run(expectedRun);

        foreach (var overload in family.Asynchronous)
        {
            var actualRun = new Scenario(script);
            var actual = await overload.Run(actualRun);

            ShouldBeSame(actual, expected, $"{overload} must agree");
            actualRun.Calls.Should().Equal(expectedRun.Calls, $"{overload} must make the same calls");
        }
    }

    private static void ShouldBeSame(object? actual, object? expected, string because)
    {
        if (actual is ResultBase actualResult && expected is ResultBase expectedResult)
        {
            actualResult.ShouldBeSameAs(expectedResult, because);
        }
        else
        {
            actual.Should().Be(expected, because);
        }
    }
}
