namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a side effect which cannot fail on a successful result only when
///     its value is of a specific type, and forward the input result.
/// </summary>
public static class DoIfOfTypeExtensions
{
    /// <typeparam name="T">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a safe side effect on a successful input result, but only when its value is
        ///     assignable to the given target type, and forwards the input result. The side effect can't
        ///     fail and therefore does not return a <see cref="Result" />.
        /// </summary>
        /// <typeparam name="TTarget">The type the value must be assignable to for the side effect to run.</typeparam>
        /// <param name="sideEffect">The safe side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public Result<T> DoIfOfType<TTarget>(Action<TTarget> sideEffect)
            where TTarget : T
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess && input.Value is TTarget value)
            {
                sideEffect(value);
            }

            return input;
        }

        /// <inheritdoc cref="DoIfOfType{T,TTarget}(Result{T},Action{TTarget})" />
        public async Task<Result<T>> DoIfOfType<TTarget>(Func<TTarget, Task> sideEffect)
            where TTarget : T
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess && input.Value is TTarget value)
            {
                await sideEffect(value).ConfigureAwait(false);
            }

            return input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="DoIfOfType{T,TTarget}(Result{T},Action{TTarget})" />
        public async Task<Result<T>> DoIfOfType<TTarget>(Action<TTarget> sideEffect)
            where TTarget : T
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).DoIfOfType<T, TTarget>(sideEffect);

        /// <inheritdoc cref="DoIfOfType{T,TTarget}(Result{T},Action{TTarget})" />
        public async Task<Result<T>> DoIfOfType<TTarget>(Func<TTarget, Task> sideEffect)
            where TTarget : T
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .DoIfOfType<T, TTarget>(sideEffect)
                .ConfigureAwait(false);
    }
}
