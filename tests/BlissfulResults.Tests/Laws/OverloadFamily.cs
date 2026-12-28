using System.Linq.Expressions;
using System.Reflection;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     One overload of a combinator, and how to call it in a <see cref="Scenario" />.
/// </summary>
internal sealed record Overload(MethodInfo Method, Func<Scenario, Task<object?>> Run)
{
    /// <inheritdoc />
    public override string ToString()
        => Overloads.GetSignature(Method);
}

/// <summary>
///     The overloads of one combinator that differ only in what is asynchronous.
/// </summary>
/// <remarks>
///     Public only because xUnit requires it of the parameters of a test.
/// </remarks>
public sealed class OverloadFamily
{
    private OverloadFamily(Overload synchronous, IReadOnlyList<Overload> asynchronous)
    {
        Synchronous = synchronous;
        Asynchronous = asynchronous;
    }

    internal Overload Synchronous { get; }

    internal IReadOnlyList<Overload> Asynchronous { get; }

    internal IEnumerable<Overload> All => Asynchronous.Prepend(Synchronous);

    /// <inheritdoc />
    public override string ToString()
        => Synchronous.ToString();

    /// <summary>
    ///     Builds a family from one call per overload. The calls are expression trees, so that the overload
    ///     the compiler resolved can be read back.
    /// </summary>
    internal static OverloadFamily Family<TOut>(
        Expression<Func<Scenario, TOut>> synchronous,
        params Expression<Func<Scenario, Task<TOut>>>[] asynchronous)
    {
        var run = synchronous.Compile();
        return new OverloadFamily(
            new Overload(MethodOf(synchronous), scenario => Task.FromResult<object?>(run(scenario))),
            asynchronous
                .Select(AsynchronousOverload)
                .ToArray());
    }

    private static Overload AsynchronousOverload<TOut>(Expression<Func<Scenario, Task<TOut>>> call)
    {
        var run = call.Compile();
        return new Overload(MethodOf(call), async scenario => await run(scenario));
    }

    private static MethodInfo MethodOf(LambdaExpression call)
        => ((MethodCallExpression)call.Body).Method;
}
