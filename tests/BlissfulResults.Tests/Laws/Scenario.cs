namespace BlissfulResults.Tests.Laws;

/// <summary>
///     What a combinator is called on, and what each delegate handed to it returns.
/// </summary>
internal sealed record Script(
    Result<object?> Input,
    Result UnitInput,
    bool Condition,
    Result<string> Step,
    Result<string> OtherStep,
    Result Effect,
    Result OtherEffect,
    string Text,
    Failure Failure);

/// <summary>
///     One call of a delegate, and what it was called with.
/// </summary>
internal sealed record Call(string Delegate, object? Argument);

/// <summary>
///     One run of a <see cref="Script" />: the inputs and delegates to hand to a combinator, recording the
///     calls. The <c>Unit</c> members belong to the non-generic <see cref="Result" />.
/// </summary>
/// <remarks>
///     A delegate and its <c>Async</c> twin record the same call. The twin does so only after it has
///     yielded, so that a missing <c>await</c> shows up as a missing call.
/// </remarks>
internal sealed class Scenario(Script script)
{
    private readonly List<Call> _calls = [];

    public IReadOnlyList<Call> Calls => _calls;

    /// <summary>
    ///     Whether any delegate was called at all. Unlike <see cref="Calls" />, this also notices one that
    ///     was started and never awaited.
    /// </summary>
    public bool AnyDelegateStarted { get; private set; }

    public Result<object?> Input => script.Input;
    public Task<Result<object?>> InputAsync => Later(Input);

    public Result UnitInput => script.UnitInput;
    public Task<Result> UnitInputAsync => Later(UnitInput);

    public Result<Result<string>> Nested => Nest(script.Step);
    public Task<Result<Result<string>>> NestedAsync => Later(Nested);
    public Result<Task<Result<string>>> NestedTask => Nest(Later(script.Step));
    public Task<Result<Task<Result<string>>>> NestedTaskAsync => Later(NestedTask);

    public Func<object?, bool> Condition => Returns<object?, bool>(nameof(Condition), script.Condition);
    public Func<object?, Task<bool>> ConditionAsync => ReturnsAsync<object?, bool>(nameof(Condition), script.Condition);

    public Func<object?, string> Convert => Returns<object?, string>(nameof(Convert), script.Text);
    public Func<object?, Task<string>> ConvertAsync => ReturnsAsync<object?, string>(nameof(Convert), script.Text);

    public Func<object?, Result<string>> Step => Returns<object?, Result<string>>(nameof(Step), script.Step);
    public Func<object?, Task<Result<string>>> StepAsync => ReturnsAsync<object?, Result<string>>(nameof(Step), script.Step);

    public Func<object?, Result<string>> OtherStep => Returns<object?, Result<string>>(nameof(OtherStep), script.OtherStep);
    public Func<object?, Task<Result<string>>> OtherStepAsync => ReturnsAsync<object?, Result<string>>(nameof(OtherStep), script.OtherStep);

    public Func<object?, Result> Effect => Returns<object?, Result>(nameof(Effect), script.Effect);
    public Func<object?, Task<Result>> EffectAsync => ReturnsAsync<object?, Result>(nameof(Effect), script.Effect);

    public Func<object?, Result> OtherEffect => Returns<object?, Result>(nameof(OtherEffect), script.OtherEffect);
    public Func<object?, Task<Result>> OtherEffectAsync => ReturnsAsync<object?, Result>(nameof(OtherEffect), script.OtherEffect);

    public Func<string, Result> TextEffect => Returns<string, Result>(nameof(TextEffect), script.Effect);
    public Func<string, Task<Result>> TextEffectAsync => ReturnsAsync<string, Result>(nameof(TextEffect), script.Effect);

    public Action<object?> Run => Runs<object?>(nameof(Run));
    public Func<object?, Task> RunAsync => ReturnsAsync<object?, bool>(nameof(Run), true);

    public Action<string> TextRun => Runs<string>(nameof(TextRun));
    public Func<string, Task> TextRunAsync => ReturnsAsync<string, bool>(nameof(TextRun), true);

    public Func<object?, Failure> ToFailure => Returns<object?, Failure>(nameof(ToFailure), script.Failure);
    public Func<Failure> UnitToFailure => WithoutArgument(Returns<object?, Failure>(nameof(UnitToFailure), script.Failure));

    public Func<Result> UnitEffect => WithoutArgument(Effect);
    public Func<Task<Result>> UnitEffectAsync => WithoutArgument(EffectAsync);

    public Func<Result<string>> UnitStep => WithoutArgument(Step);
    public Func<Task<Result<string>>> UnitStepAsync => WithoutArgument(StepAsync);

    public Func<string> UnitConvert => WithoutArgument(Convert);
    public Func<Task<string>> UnitConvertAsync => WithoutArgument(ConvertAsync);

    public Action UnitRun => () => Run(null);
    public Func<Task> UnitRunAsync => () => RunAsync(null);

    public Action<IReadOnlyList<Failure>> FailuresRun => Runs<IReadOnlyList<Failure>>(nameof(FailuresRun));
    public Func<IReadOnlyList<Failure>, Task> FailuresRunAsync
        => ReturnsAsync<IReadOnlyList<Failure>, bool>(nameof(FailuresRun), true);

    public Func<IReadOnlyList<Failure>, string> FailuresConvert
        => Returns<IReadOnlyList<Failure>, string>(nameof(FailuresConvert), script.Text);
    public Func<IReadOnlyList<Failure>, Task<string>> FailuresConvertAsync
        => ReturnsAsync<IReadOnlyList<Failure>, string>(nameof(FailuresConvert), script.Text);

    private Action<TArgument> Runs<TArgument>(string name)
        => argument =>
        {
            AnyDelegateStarted = true;
            _calls.Add(new Call(name, argument));
        };

    private Func<TArgument, TOut> Returns<TArgument, TOut>(string name, TOut outcome)
        => argument =>
        {
            AnyDelegateStarted = true;
            _calls.Add(new Call(name, argument));
            return outcome;
        };

    private Func<TArgument, Task<TOut>> ReturnsAsync<TArgument, TOut>(string name, TOut outcome)
        => async argument =>
        {
            AnyDelegateStarted = true;
            await Yield();
            _calls.Add(new Call(name, argument));
            return outcome;
        };

    private static Func<TOut> WithoutArgument<TOut>(Func<object?, TOut> function)
        => () => function(null);

    private Result<T> Nest<T>(T inner)
        => Input.IsSuccess
            ? Result.Ok(inner)
            : Result.Fail<T>(Input.Failures[0], [.. Input.Failures.Skip(1)]);

    private static async Task<T> Later<T>(T value)
    {
        await Yield();
        return value;
    }

    private static async Task Yield()
        => await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
}
