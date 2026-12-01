using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     Guards the safe API: nothing that throws on one of the tracks may be public outside
///     <c>BlissfulResults.CanThrow</c>.
/// </summary>
public class SafeSurfaceTests
{
    private const string CanThrow = "BlissfulResults.CanThrow";

    private static readonly Architecture Library =
        new ArchLoader()
            .LoadAssemblies(typeof(Result).Assembly)
            .Build();

    [Fact]
    public void A_generic_result_does_not_expose_its_value()
        => PropertyMembers()
            .That().AreDeclaredIn(typeof(Result<>))
            .And().HaveName("Value")
            .Should().NotBePublic()
            .Check(Library);

    [Fact]
    public void Only_the_can_throw_namespace_re_shapes()
        => MethodMembers()
            .That().ArePublic()
            .And().HaveNameStartingWith("Reshape")
            .Should().BeDeclaredIn(
                Types()
                    .That().ResideInNamespace(CanThrow))
            .Check(Library);

    [Fact]
    public void Only_the_can_throw_namespace_has_an_aggregator_that_throws_on_ambiguity()
        => MethodMembers()
            .That().ArePublic()
            .And().HaveNameStartingWith("SingleOrDefault")
            .Should().BeDeclaredIn(
                Types()
                    .That().ResideInNamespace(CanThrow))
            .Check(Library);
}
