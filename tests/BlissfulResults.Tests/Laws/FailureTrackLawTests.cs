using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

using AwesomeAssertions;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The two laws that hold across every combinator in the library, asserted in one place instead
///     of once per overload:
///     - a failed input short-circuits
///     - and failures never vanish.
/// </summary>
/// <remarks>
///     Every delegate handed to a combinator here throws when invoked. A passing test therefore
///     proves two things at once: the failure was forwarded, and nothing ran on the way.
/// </remarks>
public sealed class FailureTrackLawTests
{
    private static readonly InvalidOperationException Ran = new("the operation ran on a failed input");

    // The combinators whose job is to run on the failure track, so these laws do not apply to them.
    private static readonly string[] FailureTrackCombinators = ["FirstSuccessful", "IfFailed", "Match"];

    /// <summary>
    ///     One law per overload. Each is an expression tree, so the overload it covers is the one the
    ///     compiler resolved, read back from the tree — see <see cref="Every_overload_has_a_law" />.
    /// </summary>
    public static TheoryData<LawCase<Result<string>>> GenericCombinators()
        =>
        [
            Law(i => i.Append(ThrowingFunc<string, Result<int>>())),
            Law(i => i.Append(ThrowingFunc<string, int>())),
            Law(i => i.Append(ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Append(ThrowingFunc<string, Task<int>>())),
            Law(i => Lift(i).Append(ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Append(ThrowingFunc<string, int>())),
            Law(i => Lift(i).Append(ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Append(ThrowingFunc<string, Task<int>>())),
            Law(i => i.Bind(ThrowingFunc<string, Result<int>>())),
            Law(i => i.Bind(ThrowingFunc<string, Result>())),
            Law(i => i.Bind(ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Bind(ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).Bind(ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Bind(ThrowingFunc<string, Result>())),
            Law(i => Lift(i).Bind(ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Bind(ThrowingFunc<string, Task<Result>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => i.Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result<int>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Result<int>>())),
            Law(i => Lift(i).Choose(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result<int>>>(),
                ThrowingFunc<string, Task<Result<int>>>())),
            Law(i => i.Do(ThrowingAction<string>())),
            Law(i => i.Do(ThrowingFunc<string, Task>())),
            Law(i => Lift(i).Do(ThrowingAction<string>())),
            Law(i => Lift(i).Do(ThrowingFunc<string, Task>())),
            Law(i => i.DoIf(
                ThrowingFunc<string, bool>(),
                ThrowingAction<string>())),
            Law(i => i.DoIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task>())),
            Law(i => i.DoIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingAction<string>())),
            Law(i => i.DoIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task>())),
            Law(i => Lift(i).DoIf(
                ThrowingFunc<string, bool>(),
                ThrowingAction<string>())),
            Law(i => Lift(i).DoIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task>())),
            Law(i => Lift(i).DoIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingAction<string>())),
            Law(i => Lift(i).DoIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task>())),
            Law(i => i.DoIfOfType<string, string>(ThrowingAction<string>())),
            Law(i => i.DoIfOfType<string, string>(ThrowingFunc<string, Task>())),
            Law(i => Lift(i).DoIfOfType<string, string>(ThrowingAction<string>())),
            Law(i => Lift(i).DoIfOfType<string, string>(ThrowingFunc<string, Task>())),
            Law(i => i.DropValue()),
            Law(i => Lift(i).DropValue()),
            Law(i => i.Ensure(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Failure>())),
            Law(i => i.Ensure(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Failure>())),
            Law(i => Lift(i).Ensure(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Failure>())),
            Law(i => Lift(i).Ensure(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Failure>())),
            Law(i => Nested<string?>(i).EnsureNotNull(ThrowingFunc<Failure>())),
            Law(i => Lift(Nested<string?>(i)).EnsureNotNull(ThrowingFunc<Failure>())),
            Law(i => i.EnsureOfType<string, string>(ThrowingFunc<string, Failure>())),
            Law(i => Lift(i).EnsureOfType<string, string>(ThrowingFunc<string, Failure>())),
            Law(i => Nested<Result<string>>(i).Flatten()),
            Law(i => Nested<Task<Result<string>>>(i).Flatten()),
            Law(i => Lift(Nested<Result<string>>(i)).Flatten()),
            Law(i => Lift(Nested<Task<Result<string>>>(i)).Flatten()),
            Law(i => i.Map(ThrowingFunc<string, int>())),
            Law(i => i.Map(ThrowingFunc<string, Task<int>>())),
            Law(i => Lift(i).Map(ThrowingFunc<string, int>())),
            Law(i => Lift(i).Map(ThrowingFunc<string, Task<int>>())),
            Law(i => i.Reshape<string, int>()),
            Law(i => Lift(i).Reshape<string, int>()),
            Law(i => i.Tap(ThrowingFunc<string, Result>())),
            Law(i => i.Tap(ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).Tap(ThrowingFunc<string, Result>())),
            Law(i => Lift(i).Tap(ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIf(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIf(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Result>())),
            Law(i => i.TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, bool>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Result>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIfElse(
                ThrowingFunc<string, Task<bool>>(),
                ThrowingFunc<string, Task<Result>>(),
                ThrowingFunc<string, Task<Result>>())),
            Law(i => i.TapIfOfType<string, string>(ThrowingFunc<string, Result>())),
            Law(i => i.TapIfOfType<string, string>(ThrowingFunc<string, Task<Result>>())),
            Law(i => Lift(i).TapIfOfType<string, string>(ThrowingFunc<string, Result>())),
            Law(i => Lift(i).TapIfOfType<string, string>(ThrowingFunc<string, Task<Result>>()))
        ];

    /// <inheritdoc cref="GenericCombinators" />
    public static TheoryData<LawCase<Result>> NonGenericCombinators()
        =>
        [
            Law(n => n.Bind(ThrowingFunc<Result<int>>())),
            Law(n => n.Bind(ThrowingFunc<Result>())),
            Law(n => n.Bind(ThrowingFunc<Task<Result<int>>>())),
            Law(n => n.Bind(ThrowingFunc<Task<Result>>())),
            Law(n => Lift(n).Bind(ThrowingFunc<Result<int>>())),
            Law(n => Lift(n).Bind(ThrowingFunc<Result>())),
            Law(n => Lift(n).Bind(ThrowingFunc<Task<Result<int>>>())),
            Law(n => Lift(n).Bind(ThrowingFunc<Task<Result>>())),
            Law(n => n.Do(ThrowingAction())),
            Law(n => n.Do(ThrowingFunc<Task>())),
            Law(n => Lift(n).Do(ThrowingAction())),
            Law(n => Lift(n).Do(ThrowingFunc<Task>())),
            Law(n => n.Produce(ThrowingFunc<int>())),
            Law(n => n.Produce(ThrowingFunc<Task<int>>())),
            Law(n => Lift(n).Produce(ThrowingFunc<int>())),
            Law(n => Lift(n).Produce(ThrowingFunc<Task<int>>())),
            Law(n => n.Reshape<int>()),
            Law(n => n.Tap(ThrowingFunc<Result>())),
            Law(n => n.Tap(ThrowingFunc<Task<Result>>())),
            Law(n => Lift(n).Tap(ThrowingFunc<Result>())),
            Law(n => Lift(n).Tap(ThrowingFunc<Task<Result>>()))
        ];

    [Theory]
    [MemberData(nameof(GenericCombinators))]
    public async Task A_failed_generic_input_short_circuits_and_keeps_its_failures(LawCase<Result<string>> law)
    {
        var result = await law.Apply(MockResults.GenericSomethingBroke());

        result.IsFailure.Should().BeTrue($"{law} must forward a failed input");
        result.Failures.Should().Equal(
            [TestFailures.SomethingBroke()],
            $"{law} must not lose or alter the failures it forwards");
    }

    [Theory]
    [MemberData(nameof(NonGenericCombinators))]
    public async Task A_failed_non_generic_input_short_circuits_and_keeps_its_failures(LawCase<Result> law)
    {
        var result = await law.Apply(MockResults.SomethingBroke());

        result.IsFailure.Should().BeTrue($"{law} must forward a failed input");
        result.Failures.Should().Equal(
            [TestFailures.SomethingBroke()],
            $"{law} must not lose or alter the failures it forwards");
    }

    [Fact]
    public async Task A_successful_chain_of_side_effects_forwards_the_value_untouched()
    {
        var result = await MockResults
            .GenericThatWorked()
            .Do(_ => { })
            .DoIf(_ => true, _ => { })
            .Tap(_ => Result.Ok())
            .TapIf(_ => true, _ => Result.Ok())
            .TapIfElse(_ => true, _ => Result.Ok(), _ => Result.Ok())
            .IfFailed(_ => throw new InvalidOperationException("the result was not failed"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(MockResults.Value);
        result.Failures.Should().BeEmpty();
    }

    [Fact]
    public void A_successful_result_can_never_carry_a_failure()
    {
        Result
            .Ok().Failures
            .Should().BeEmpty();
        Result
            .Ok("value").Failures
            .Should().BeEmpty();
        Result
            .Fail(TestFailures.SomethingBroke()).Failures
            .Should().NotBeEmpty();
    }

    [Fact]
    public void Every_overload_has_a_law()
    {
        var expected = typeof(Result).Assembly
            .GetExportedTypes()
            .Where(type => type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(PublicStatic))
            .Where(method => method.IsDefined(typeof(ExtensionAttribute)))
            .Where(method => !FailureTrackCombinators.Contains(method.Name))
            .Append(typeof(Result<>).GetMethod(nameof(Result<>.DropValue))!)
            .ToArray();
        var covered = GenericCombinators()
            .Select(row => row.Data.Method)
            .Concat(
                NonGenericCombinators()
                    .Select(row => row.Data.Method))
            .ToArray();

        var coveredIdentities = covered
            .Select(Identity)
            .ToHashSet();

        expected
            .Where(method => !coveredIdentities.Contains(Identity(method)))
            .Select(Signature)
            .Should().BeEmpty("every short-circuiting overload needs a law");
        covered
            .GroupBy(Identity)
            .Where(laws => laws.Count() > 1)
            .Select(laws => Signature(laws.First()))
            .Should().BeEmpty("each overload needs exactly one law");
    }

    /// <summary>
    ///     A call to one combinator overload, as an expression tree so the overload can be read back.
    /// </summary>
    /// <typeparam name="TInput">The type of the failed input the call is made on.</typeparam>
    /// <param name="Call">The call; its outermost method call is the overload under test.</param>
    public sealed record LawCase<TInput>(Expression<Func<TInput, object>> Call)
    {
        private readonly Func<TInput, object> _compiled = Call.Compile();

        /// <summary>The overload the compiler resolved the call to.</summary>
        public MethodInfo Method
            => ((MethodCallExpression)Call.Body).Method;

        /// <summary>Makes the call, awaiting it when the overload is asynchronous.</summary>
        public async Task<ResultBase> Apply(TInput input)
        {
            switch (_compiled(input))
            {
                case Task task:
                    await task;
                    return (ResultBase)task
                        .GetType()
                        .GetProperty(nameof(Task<>.Result))!
                        .GetValue(task)!;
                case var result:
                    return (ResultBase)result;
            }
        }

        /// <inheritdoc />
        public override string ToString()
            => Signature(Method);
    }

    private static LawCase<Result<string>> Law(Expression<Func<Result<string>, object>> call)
        => new(call);

    private static LawCase<Result> Law(Expression<Func<Result, object>> call)
        => new(call);

    private const BindingFlags PublicStatic = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // Identifies a method across generic instantiations: Map<string, int> is Map<TInput, TTarget>.
    private static (Module, int) Identity(MethodInfo method)
        => (method.Module, method.MetadataToken);

    // E.g. "Map(Task<Result<TInput>>, Func<TInput,TTarget>)", for the test names and messages.
    private static string Signature(MethodInfo method)
    {
        var definition = method.IsGenericMethod
            ? method.GetGenericMethodDefinition()
            : method;
        var parameters = definition
            .GetParameters()
            .Select(parameter => TypeName(parameter.ParameterType));
        return $"{definition.DeclaringType!.Name.Split('`')[0]}.{definition.Name}({string.Join(", ", parameters)})";
    }

    private static string TypeName(Type type)
    {
        if (!type.IsGenericType)
        {
            return type.Name;
        }

        var arguments = type
            .GetGenericArguments()
            .Select(TypeName);
        return $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(",", arguments)}>";
    }

    private static Func<TOut> ThrowingFunc<TOut>()
        => () => throw Ran;

    private static Func<TIn, TOut> ThrowingFunc<TIn, TOut>()
        => _ => throw Ran;

    private static Action ThrowingAction()
        => () => throw Ran;

    private static Action<TIn> ThrowingAction<TIn>()
        => _ => throw Ran;

    private static Task<TResult> Lift<TResult>(TResult result)
        => Task.FromResult(result);

    // The failed input, re-shaped to another value type with the same failures.
    private static Result<T> Nested<T>(Result<string> input)
        => input.Reshape<string, T>();
}
