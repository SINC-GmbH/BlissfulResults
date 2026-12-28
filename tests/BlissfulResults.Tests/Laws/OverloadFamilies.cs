using System.Reflection;

using BlissfulResults.Extensions;

using static BlissfulResults.Tests.Laws.OverloadFamily;

namespace BlissfulResults.Tests.Laws;

/// <summary>
///     The families of overloads that must agree, per extension class, the synchronous overload first.
/// </summary>
internal static class OverloadFamilies
{
    public static TheoryData<OverloadFamily> Append()
        =>
        [
            Family(
                s => s.Input.Append(s.Convert),
                s => s.Input.Append(s.ConvertAsync),
                s => s.InputAsync.Append(s.Convert),
                s => s.InputAsync.Append(s.ConvertAsync)),
            Family(
                s => s.Input.Append(s.Step),
                s => s.Input.Append(s.StepAsync),
                s => s.InputAsync.Append(s.Step),
                s => s.InputAsync.Append(s.StepAsync))
        ];

    public static TheoryData<OverloadFamily> Bind()
        =>
        [
            Family(
                s => s.Input.Bind(s.Step),
                s => s.Input.Bind(s.StepAsync),
                s => s.InputAsync.Bind(s.Step),
                s => s.InputAsync.Bind(s.StepAsync)),
            Family(
                s => s.Input.Bind(s.Effect),
                s => s.Input.Bind(s.EffectAsync),
                s => s.InputAsync.Bind(s.Effect),
                s => s.InputAsync.Bind(s.EffectAsync)),
            Family(
                s => s.UnitInput.Bind(s.UnitStep),
                s => s.UnitInput.Bind(s.UnitStepAsync),
                s => s.UnitInputAsync.Bind(s.UnitStep),
                s => s.UnitInputAsync.Bind(s.UnitStepAsync)),
            Family(
                s => s.UnitInput.Bind(s.UnitEffect),
                s => s.UnitInput.Bind(s.UnitEffectAsync),
                s => s.UnitInputAsync.Bind(s.UnitEffect),
                s => s.UnitInputAsync.Bind(s.UnitEffectAsync))
        ];

    public static TheoryData<OverloadFamily> Choose()
        =>
        [
            Family(
                s => s.Input.Choose(
                    s.Condition,
                    s.Step,
                    s.OtherStep),
                s => s.Input.Choose(
                    s.Condition,
                    s.Step,
                    s.OtherStepAsync),
                s => s.Input.Choose(
                    s.Condition,
                    s.StepAsync,
                    s.OtherStep),
                s => s.Input.Choose(
                    s.Condition,
                    s.StepAsync,
                    s.OtherStepAsync),
                s => s.Input.Choose(
                    s.ConditionAsync,
                    s.Step,
                    s.OtherStep),
                s => s.Input.Choose(
                    s.ConditionAsync,
                    s.Step,
                    s.OtherStepAsync),
                s => s.Input.Choose(
                    s.ConditionAsync,
                    s.StepAsync,
                    s.OtherStep),
                s => s.Input.Choose(
                    s.ConditionAsync,
                    s.StepAsync,
                    s.OtherStepAsync),
                s => s.InputAsync.Choose(
                    s.Condition,
                    s.Step,
                    s.OtherStep),
                s => s.InputAsync.Choose(
                    s.Condition,
                    s.Step,
                    s.OtherStepAsync),
                s => s.InputAsync.Choose(
                    s.Condition,
                    s.StepAsync,
                    s.OtherStep),
                s => s.InputAsync.Choose(
                    s.Condition,
                    s.StepAsync,
                    s.OtherStepAsync),
                s => s.InputAsync.Choose(
                    s.ConditionAsync,
                    s.Step,
                    s.OtherStep),
                s => s.InputAsync.Choose(
                    s.ConditionAsync,
                    s.Step,
                    s.OtherStepAsync),
                s => s.InputAsync.Choose(
                    s.ConditionAsync,
                    s.StepAsync,
                    s.OtherStep),
                s => s.InputAsync.Choose(
                    s.ConditionAsync,
                    s.StepAsync,
                    s.OtherStepAsync))
        ];

    public static TheoryData<OverloadFamily> Do()
        =>
        [
            Family(
                s => s.Input.Do(s.Run),
                s => s.Input.Do(s.RunAsync),
                s => s.InputAsync.Do(s.Run),
                s => s.InputAsync.Do(s.RunAsync)),
            Family(
                s => s.UnitInput.Do(s.UnitRun),
                s => s.UnitInput.Do(s.UnitRunAsync),
                s => s.UnitInputAsync.Do(s.UnitRun),
                s => s.UnitInputAsync.Do(s.UnitRunAsync))
        ];

    public static TheoryData<OverloadFamily> DoIf()
        =>
        [
            Family(
                s => s.Input.DoIf(
                    s.Condition,
                    s.Run),
                s => s.Input.DoIf(
                    s.Condition,
                    s.RunAsync),
                s => s.Input.DoIf(
                    s.ConditionAsync,
                    s.Run),
                s => s.Input.DoIf(
                    s.ConditionAsync,
                    s.RunAsync),
                s => s.InputAsync.DoIf(
                    s.Condition,
                    s.Run),
                s => s.InputAsync.DoIf(
                    s.Condition,
                    s.RunAsync),
                s => s.InputAsync.DoIf(
                    s.ConditionAsync,
                    s.Run),
                s => s.InputAsync.DoIf(
                    s.ConditionAsync,
                    s.RunAsync))
        ];

    public static TheoryData<OverloadFamily> DoIfOfType()
        =>
        [
            Family(
                s => s.Input.DoIfOfType<object?, string>(s.TextRun),
                s => s.Input.DoIfOfType<object?, string>(s.TextRunAsync),
                s => s.InputAsync.DoIfOfType<object?, string>(s.TextRun),
                s => s.InputAsync.DoIfOfType<object?, string>(s.TextRunAsync))
        ];

    public static TheoryData<OverloadFamily> Conversion()
        =>
        [
            Family(
                s => s.Input.DropValue(),
                s => s.InputAsync.DropValue())
        ];

    public static TheoryData<OverloadFamily> Ensure()
        =>
        [
            Family(
                s => s.Input.Ensure(
                    s.Condition,
                    s.ToFailure),
                s => s.Input.Ensure(
                    s.ConditionAsync,
                    s.ToFailure),
                s => s.InputAsync.Ensure(
                    s.Condition,
                    s.ToFailure),
                s => s.InputAsync.Ensure(
                    s.ConditionAsync,
                    s.ToFailure)),
            Family(
                s => s.Input.EnsureNotNull(s.UnitToFailure),
                s => s.InputAsync.EnsureNotNull(s.UnitToFailure)),
            Family(
                s => s.Input.EnsureOfType<object?, string>(s.ToFailure),
                s => s.InputAsync.EnsureOfType<object?, string>(s.ToFailure))
        ];

    public static TheoryData<OverloadFamily> Flatten()
        =>
        [
            Family(
                s => s.Nested.Flatten(),
                s => s.NestedTask.Flatten(),
                s => s.NestedAsync.Flatten(),
                s => s.NestedTaskAsync.Flatten())
        ];

    public static TheoryData<OverloadFamily> IfFailed()
        =>
        [
            Family(
                s => s.Input.IfFailed(s.FailuresRun),
                s => s.Input.IfFailed(s.FailuresRunAsync),
                s => s.InputAsync.IfFailed(s.FailuresRun),
                s => s.InputAsync.IfFailed(s.FailuresRunAsync)),
            Family(
                s => s.UnitInput.IfFailed(s.FailuresRun),
                s => s.UnitInput.IfFailed(s.FailuresRunAsync),
                s => s.UnitInputAsync.IfFailed(s.FailuresRun),
                s => s.UnitInputAsync.IfFailed(s.FailuresRunAsync))
        ];

    public static TheoryData<OverloadFamily> Map()
        =>
        [
            Family(
                s => s.Input.Map(s.Convert),
                s => s.Input.Map(s.ConvertAsync),
                s => s.InputAsync.Map(s.Convert),
                s => s.InputAsync.Map(s.ConvertAsync))
        ];

    public static TheoryData<OverloadFamily> Match()
        =>
        [
            Family(
                s => s.Input.Match(
                    s.Convert,
                    s.FailuresConvert),
                s => s.Input.Match(
                    s.ConvertAsync,
                    s.FailuresConvertAsync),
                s => s.InputAsync.Match(
                    s.Convert,
                    s.FailuresConvert),
                s => s.InputAsync.Match(
                    s.ConvertAsync,
                    s.FailuresConvertAsync)),
            Family(
                s => s.UnitInput.Match(
                    s.UnitConvert,
                    s.FailuresConvert),
                s => s.UnitInput.Match(
                    s.UnitConvertAsync,
                    s.FailuresConvertAsync),
                s => s.UnitInputAsync.Match(
                    s.UnitConvert,
                    s.FailuresConvert),
                s => s.UnitInputAsync.Match(
                    s.UnitConvertAsync,
                    s.FailuresConvertAsync))
        ];

    public static TheoryData<OverloadFamily> Produce()
        =>
        [
            Family(
                s => s.UnitInput.Produce(s.UnitConvert),
                s => s.UnitInput.Produce(s.UnitConvertAsync),
                s => s.UnitInputAsync.Produce(s.UnitConvert),
                s => s.UnitInputAsync.Produce(s.UnitConvertAsync))
        ];

    public static TheoryData<OverloadFamily> Tap()
        =>
        [
            Family(
                s => s.Input.Tap(s.Effect),
                s => s.Input.Tap(s.EffectAsync),
                s => s.InputAsync.Tap(s.Effect),
                s => s.InputAsync.Tap(s.EffectAsync)),
            Family(
                s => s.UnitInput.Tap(s.UnitEffect),
                s => s.UnitInput.Tap(s.UnitEffectAsync),
                s => s.UnitInputAsync.Tap(s.UnitEffect),
                s => s.UnitInputAsync.Tap(s.UnitEffectAsync))
        ];

    public static TheoryData<OverloadFamily> TapIf()
        =>
        [
            Family(
                s => s.Input.TapIf(
                    s.Condition,
                    s.Effect),
                s => s.Input.TapIf(
                    s.Condition,
                    s.EffectAsync),
                s => s.Input.TapIf(
                    s.ConditionAsync,
                    s.Effect),
                s => s.Input.TapIf(
                    s.ConditionAsync,
                    s.EffectAsync),
                s => s.InputAsync.TapIf(
                    s.Condition,
                    s.Effect),
                s => s.InputAsync.TapIf(
                    s.Condition,
                    s.EffectAsync),
                s => s.InputAsync.TapIf(
                    s.ConditionAsync,
                    s.Effect),
                s => s.InputAsync.TapIf(
                    s.ConditionAsync,
                    s.EffectAsync))
        ];

    public static TheoryData<OverloadFamily> TapIfElse()
        =>
        [
            Family(
                s => s.Input.TapIfElse(
                    s.Condition,
                    s.Effect,
                    s.OtherEffect),
                s => s.Input.TapIfElse(
                    s.Condition,
                    s.Effect,
                    s.OtherEffectAsync),
                s => s.Input.TapIfElse(
                    s.Condition,
                    s.EffectAsync,
                    s.OtherEffect),
                s => s.Input.TapIfElse(
                    s.Condition,
                    s.EffectAsync,
                    s.OtherEffectAsync),
                s => s.Input.TapIfElse(
                    s.ConditionAsync,
                    s.Effect,
                    s.OtherEffect),
                s => s.Input.TapIfElse(
                    s.ConditionAsync,
                    s.Effect,
                    s.OtherEffectAsync),
                s => s.Input.TapIfElse(
                    s.ConditionAsync,
                    s.EffectAsync,
                    s.OtherEffect),
                s => s.Input.TapIfElse(
                    s.ConditionAsync,
                    s.EffectAsync,
                    s.OtherEffectAsync),
                s => s.InputAsync.TapIfElse(
                    s.Condition,
                    s.Effect,
                    s.OtherEffect),
                s => s.InputAsync.TapIfElse(
                    s.Condition,
                    s.Effect,
                    s.OtherEffectAsync),
                s => s.InputAsync.TapIfElse(
                    s.Condition,
                    s.EffectAsync,
                    s.OtherEffect),
                s => s.InputAsync.TapIfElse(
                    s.Condition,
                    s.EffectAsync,
                    s.OtherEffectAsync),
                s => s.InputAsync.TapIfElse(
                    s.ConditionAsync,
                    s.Effect,
                    s.OtherEffect),
                s => s.InputAsync.TapIfElse(
                    s.ConditionAsync,
                    s.Effect,
                    s.OtherEffectAsync),
                s => s.InputAsync.TapIfElse(
                    s.ConditionAsync,
                    s.EffectAsync,
                    s.OtherEffect),
                s => s.InputAsync.TapIfElse(
                    s.ConditionAsync,
                    s.EffectAsync,
                    s.OtherEffectAsync))
        ];

    public static TheoryData<OverloadFamily> TapIfOfType()
        =>
        [
            Family(
                s => s.Input.TapIfOfType<object?, string>(s.TextEffect),
                s => s.Input.TapIfOfType<object?, string>(s.TextEffectAsync),
                s => s.InputAsync.TapIfOfType<object?, string>(s.TextEffect),
                s => s.InputAsync.TapIfOfType<object?, string>(s.TextEffectAsync))
        ];

    /// <summary>
    ///     The families a theory runs on, read from its attributes, so that a family it does not run does
    ///     not count as covered.
    /// </summary>
    internal static IEnumerable<OverloadFamily> CheckedBy(Type testClass, string theory)
        => testClass
            .GetMethod(theory)!
            .GetCustomAttributes<MemberDataAttribute>()
            .Select(attribute => (attribute.MemberType ?? testClass).GetMethod(attribute.MemberName)!)
            .SelectMany(method => (TheoryData<OverloadFamily>)method.Invoke(null, null)!)
            .Select(row => row.Data);
}
