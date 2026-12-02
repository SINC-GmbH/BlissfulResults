namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a may-fail side effect on a successful result only when its value
///     is of a specific type, and forward it, failing if the executed side effect fails.
/// </summary>
public static class TapIfOfTypeExtensions
{
    /// <typeparam name="T">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a side effect on a successful input result, but only when its value is assignable
        ///     to the given target type. It forwards the input result when the side effect succeeds or the
        ///     value is not of the target type, else the side effect's failures.
        /// </summary>
        /// <typeparam name="TTarget">The type the value must be assignable to for the side effect to run.</typeparam>
        /// <param name="sideEffect">The side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public Result<T> TapIfOfType<TTarget>(Func<TTarget, Result> sideEffect)
            where TTarget : T
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure || input.Value is not TTarget value)
            {
                return input;
            }

            var sideEffectResult = sideEffect(value);
            return sideEffectResult.IsFailure
                ? sideEffectResult.Reshape<T>()
                : input;
        }

        /// <inheritdoc cref="TapIfOfType{T,TTarget}(Result{T},Func{TTarget,Result})" />
        public async Task<Result<T>> TapIfOfType<TTarget>(Func<TTarget, Task<Result>> sideEffect)
            where TTarget : T
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure || input.Value is not TTarget value)
            {
                return input;
            }

            var sideEffectResult = await sideEffect(value).ConfigureAwait(false);
            return sideEffectResult.IsFailure
                ? sideEffectResult.Reshape<T>()
                : input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="TapIfOfType{T,TTarget}(Result{T},Func{TTarget,Result})" />
        public async Task<Result<T>> TapIfOfType<TTarget>(Func<TTarget, Result> sideEffect)
            where TTarget : T
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).TapIfOfType<T, TTarget>(sideEffect);

        /// <inheritdoc cref="TapIfOfType{T,TTarget}(Result{T},Func{TTarget,Result})" />
        public async Task<Result<T>> TapIfOfType<TTarget>(Func<TTarget, Task<Result>> sideEffect)
            where TTarget : T
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .TapIfOfType<T, TTarget>(sideEffect)
                .ConfigureAwait(false);
    }
}
