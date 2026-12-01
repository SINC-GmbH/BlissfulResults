using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The package's promise: it depends on nothing but the framework, and its public surface is
///     confined to its three namespaces.
/// </summary>
public class PackagingTests
{
    private static readonly System.Reflection.Assembly LibraryAssembly = typeof(Result).Assembly;

    private static readonly Architecture Library = new ArchLoader()
        .LoadAssemblies(LibraryAssembly)
        .Build();

    [Fact]
    public void The_library_has_no_third_party_dependencies()
        => Types()
            .That().ResideInAssembly(LibraryAssembly)
            .Should().NotDependOnAny(
                Types(true)
                    .That().DoNotResideInAssembly(LibraryAssembly)
                    .And().DoNotResideInNamespaceMatching(@"^System(\..+)?$"))
            .Because("the whole point of the failure shape living here is that this package pulls in nothing")
            .Check(Library);

    [Fact]
    public void The_public_surface_lives_in_three_namespaces()
        => Types()
            .That().ArePublic()
            .Should().ResideInNamespaceMatching(@"^BlissfulResults(\.Extensions|\.CanThrow)?$")
            .Check(Library);
}
