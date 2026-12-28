using BlissfulResults.Extensions;
using FsCheck.Xunit;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The functor and monad laws, and the combinators that are defined by <c>Bind</c> and <c>Map</c>.
/// </summary>
/// <remarks>
///     Stated for the synchronous overloads only; <see cref="OverloadAgreementTests" /> carries them over to
///     the asynchronous ones.
/// </remarks>
[Properties(Arbitrary = [typeof(Arbitraries)])]
public sealed class CombinatorLawTests
{
    [Property]
    public void Map_preserves_identity(Result<int> result)
        => result
            .Map(value => value)
            .ShouldBeSameAs(result);

    [Property]
    public void Map_preserves_composition(Result<int> result, Func<int, int> f, Func<int, int> g)
        => result
            .Map(f)
            .Map(g)
            .ShouldBeSameAs(result.Map(value => g(f(value))));

    [Property]
    public void Ok_is_the_left_identity_of_Bind(int value, Func<int, Result<int>> f)
        => Result
            .Ok(value)
            .Bind(f)
            .ShouldBeSameAs(f(value));

    [Property]
    public void Ok_is_the_right_identity_of_Bind(Result<int> result)
        => result
            .Bind(value => Result.Ok(value))
            .ShouldBeSameAs(result);

    [Property]
    public void Bind_is_associative(Result<int> result, Func<int, Result<int>> f, Func<int, Result<int>> g)
        => result
            .Bind(f)
            .Bind(g)
            .ShouldBeSameAs(result.Bind(value => f(value).Bind(g)));

    [Property]
    public void Non_generic_Bind_has_Ok_as_its_identity(Result result)
    {
        Result
            .Ok()
            .Bind(() => result)
            .ShouldBeSameAs(result);
        result
            .Bind(() => Result.Ok())
            .ShouldBeSameAs(result);
    }

    [Property]
    public void Non_generic_Bind_is_associative(Result a, Result b, Result c)
        => a
            .Bind(() => b)
            .Bind(() => c)
            .ShouldBeSameAs(a.Bind(() => b.Bind(() => c)));

    [Property]
    public void Map_is_Bind_with_Ok(Result<int> result, Func<int, int> f)
        => result
            .Map(f)
            .ShouldBeSameAs(result.Bind(value => Result.Ok(f(value))));

    [Property]
    public void Flatten_is_Bind_with_the_identity(Result<Result<int>> nested)
        => nested
            .Flatten()
            .ShouldBeSameAs(nested.Bind(inner => inner));

    [Property]
    public void Choose_is_Bind_with_a_conditional(
        Result<int> result,
        Func<int, bool> condition,
        Func<int, Result<int>> ifTrue,
        Func<int, Result<int>> ifFalse)
        => result
            .Choose(condition, ifTrue, ifFalse)
            .ShouldBeSameAs(result.Bind(value => condition(value) ? ifTrue(value) : ifFalse(value)));

    [Property]
    public void Append_of_a_value_is_Map_to_a_pair(Result<int> result, Func<int, int> f)
        => result
            // CLAUDE: Why does this compile? Does Append not require a func that produces a Result?
            .Append(f)
            .ShouldBeSameAs(result.Map(value => (value, f(value))));

    [Property]
    public void Append_of_a_result_is_Bind_then_Map_to_a_pair(Result<int> result, Func<int, Result<int>> f)
        => result
            .Append(f)
            .ShouldBeSameAs(result.Bind(value => f(value).Map(produced => (value, produced))));

    [Property]
    public void Tap_is_Bind_that_returns_to_the_value(Result<int> result, Func<int, Result> f)
        => result
            .Tap(f)
            .ShouldBeSameAs(result.Bind(value => f(value).Produce(() => value)));

    [Property]
    public void TapIfElse_is_Tap_with_a_conditional(
        Result<int> result,
        Func<int, bool> condition,
        Func<int, Result> ifTrue,
        Func<int, Result> ifFalse)
        => result
            .TapIfElse(condition, ifTrue, ifFalse)
            .ShouldBeSameAs(result.Tap(value => condition(value) ? ifTrue(value) : ifFalse(value)));

    [Property]
    public void TapIf_is_Tap_that_may_do_nothing(Result<int> result, Func<int, bool> condition, Func<int, Result> f)
        => result
            .TapIf(condition, f)
            .ShouldBeSameAs(result.Tap(value => condition(value) ? f(value) : Result.Ok()));

    [Property]
    public void Ensure_is_Bind_that_fails_unless_the_condition_holds(
        Result<int> result,
        Func<int, bool> condition,
        Func<int, Failure> onFailure)
        => result
            .Ensure(condition, onFailure)
            .ShouldBeSameAs(
                result.Bind(value => condition(value) ? Result.Ok(value) : Result.Fail<int>(onFailure(value))));
}
