namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a side effect which cannot fail on a successful result and forward
///     the input result.
/// </summary>
public static class DoExtensions
{
    /// <typeparam name="T">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a safe side effect on a successful input result and forwards the input result.
        ///     The side effect can't fail and therefore does not return a <see cref="Result" />.
        /// </summary>
        /// <param name="sideEffect">The safe side effect operation.</param>
        /// <returns>The input result.</returns>
        public Result<T> Do(Action<T> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess)
            {
                sideEffect(input.Value);
            }

            return input;
        }

        /// <summary>
        ///     Performs a safe asynchronous side effect on a successful input result and forwards the
        ///     input result. The side effect can't fail and therefore does not return a
        ///     <see cref="Result" />.
        /// </summary>
        /// <param name="sideEffect">The asynchronous safe side effect operation.</param>
        /// <returns>The input result.</returns>
        public async Task<Result<T>> Do(Func<T, Task> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess)
            {
                await sideEffect(input.Value).ConfigureAwait(false);
            }

            return input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="Do{T}(Result{T},Action{T})" />
        public async Task<Result<T>> Do(Action<T> sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).Do(sideEffect);

        /// <inheritdoc cref="Do{T}(Result{T},Func{T,Task})" />
        public async Task<Result<T>> Do(Func<T, Task> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .Do(sideEffect)
                .ConfigureAwait(false);
    }

    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Performs a safe side effect on a successful input result and forwards the input result.
        ///     The side effect can't fail and therefore does not return a <see cref="Result" />.
        /// </summary>
        /// <param name="sideEffect">The safe side effect operation.</param>
        /// <returns>The input result.</returns>
        public Result Do(Action sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess)
            {
                sideEffect();
            }

            return input;
        }

        /// <summary>
        ///     Performs a safe asynchronous side effect on a successful input result and forwards the
        ///     input result. The side effect can't fail and therefore does not return a
        ///     <see cref="Result" />.
        /// </summary>
        /// <param name="sideEffect">The asynchronous safe side effect operation.</param>
        /// <returns>The input result.</returns>
        public async Task<Result> Do(Func<Task> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsSuccess)
            {
                await sideEffect().ConfigureAwait(false);
            }

            return input;
        }
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Do(Result,Action)" />
        public async Task<Result> Do(Action sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).Do(sideEffect);

        /// <inheritdoc cref="Do(Result,Func{Task})" />
        public async Task<Result> Do(Func<Task> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .Do(sideEffect)
                .ConfigureAwait(false);
    }
}
