namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that ensure the value of a successful result satisfies a condition, failing
///     it otherwise.
/// </summary>
public static class EnsureExtensions
{
    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TInput>(Result<TInput> input)
    {
        /// <summary>
        ///     Ensures the value of a result satisfies a given condition.
        /// </summary>
        /// <example>
        ///     <code>
        /// var result = GetSomeData(someId)
        ///     .Ensure(data => data.IsValid, data => Failures.Invalid(data.Id))
        ///     .Bind(...);
        ///     </code>
        /// </example>
        /// <param name="condition">The condition that is evaluated using the value.</param>
        /// <param name="onFailure">Produces the failure in case the condition is not met.</param>
        /// <returns>The input result, or the produced failure.</returns>
        public Result<TInput> Ensure(
            Func<TInput, bool> condition,
            Func<TInput, Failure> onFailure)
            => input.GuardNotNull(condition, onFailure).IsFailure || condition(input.Value)
                ? input
                : Result.Fail<TInput>(onFailure(input.Value));

        /// <inheritdoc cref="Ensure{TInput}(Result{TInput},Func{TInput,bool},Func{TInput,Failure})" />
        public async Task<Result<TInput>> Ensure(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Failure> onFailure)
            => input.GuardNotNull(condition, onFailure).IsFailure || await condition(input.Value).ConfigureAwait(false)
                ? input
                : Result.Fail<TInput>(onFailure(input.Value));

        /// <summary>
        ///     Ensures the value of a result is assignable to the given target type and narrows it to
        ///     that type, failing otherwise.
        /// </summary>
        /// <remarks>
        ///     The assertive, type-narrowing counterpart to the conditional
        ///     <see cref="TapIfOfTypeExtensions.TapIfOfType{T,TTarget}(Result{T},Func{TTarget,Result})" />
        ///     and <see cref="DoIfOfTypeExtensions.DoIfOfType{T,TTarget}(Result{T},Action{TTarget})" />:
        ///     where those skip when the value is not of the target type, this one fails.
        /// </remarks>
        /// <example>
        ///     <code>
        /// var result = GetOrder(id)
        ///     .EnsureOfType&lt;Order, SubmittedOrder&gt;(
        ///         order => Failures.OrderNotSubmitted(order.Id))
        ///     .Bind(...);
        ///     </code>
        /// </example>
        /// <typeparam name="TTarget">The type the value must be assignable to.</typeparam>
        /// <param name="onFailure">Produces the failure in case the value is not of the target type.</param>
        /// <returns>A result of the narrowed target type.</returns>
        public Result<TTarget> EnsureOfType<TTarget>(Func<TInput, Failure> onFailure)
            where TTarget : TInput
            => input
                .GuardNotNull(onFailure)
                .Ensure(value => value is TTarget, onFailure)
                .Map(value => (TTarget)value!);
    }

    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <inheritdoc cref="Ensure{TInput}(Result{TInput},Func{TInput,bool},Func{TInput,Failure})" />
        public async Task<Result<TInput>> Ensure(
            Func<TInput, bool> condition,
            Func<TInput, Failure> onFailure)
            => (await inputTask.GuardNotNull(condition, onFailure).ConfigureAwait(false)).Ensure(condition, onFailure);

        /// <inheritdoc cref="Ensure{TInput}(Result{TInput},Func{TInput,bool},Func{TInput,Failure})" />
        public async Task<Result<TInput>> Ensure(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Failure> onFailure)
            => await (await inputTask.GuardNotNull(condition, onFailure).ConfigureAwait(false))
                .Ensure(condition, onFailure)
                .ConfigureAwait(false);

        /// <inheritdoc cref="EnsureOfType{TInput,TTarget}(Result{TInput},Func{TInput,Failure})" />
        public async Task<Result<TTarget>> EnsureOfType<TTarget>(Func<TInput, Failure> onFailure)
            where TTarget : TInput
            => (await inputTask.GuardNotNull(onFailure).ConfigureAwait(false)).EnsureOfType<TInput, TTarget>(onFailure);
    }

    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TInput>(Result<TInput?> input)
    {
        /// <summary>
        ///     Ensures the value of a result is not <c>null</c> and narrows the type from
        ///     <typeparamref name="TInput" />? to <typeparamref name="TInput" />.
        /// </summary>
        /// <param name="onFailure">Produces the failure in case the value is <c>null</c>.</param>
        /// <returns>A result of the non-nullable type.</returns>
        public Result<TInput> EnsureNotNull(Func<Failure> onFailure)
            => input
                .GuardNotNull(onFailure)
                .Ensure(value => value is not null, _ => onFailure())
                .Map(value => value!);
    }

    extension<TInput>(Task<Result<TInput?>> inputTask)
    {
        /// <inheritdoc cref="EnsureNotNull{TInput}(Result{TInput},Func{Failure})" />
        public async Task<Result<TInput>> EnsureNotNull(Func<Failure> onFailure)
            => (await inputTask.GuardNotNull(onFailure).ConfigureAwait(false)).EnsureNotNull(onFailure);
    }
}
