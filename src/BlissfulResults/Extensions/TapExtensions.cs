namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a may-fail side effect on a successful result and forward it,
///     failing if the side effect fails.
/// </summary>
public static class TapExtensions
{
    /// <typeparam name="T">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a side effect on a successful input result and forwards the input result
        ///     when the side effect succeeds, else the side effect's failures.
        /// </summary>
        /// <param name="sideEffect">The side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public Result<T> Tap(Func<T, Result> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                return input;
            }

            var sideEffectResult = sideEffect(input.Value);
            return sideEffectResult.IsFailure
                ? sideEffectResult.Reshape<T>()
                : input;
        }

        /// <summary>
        ///     Performs an asynchronous side effect on a successful input result and forwards the input
        ///     result when the side effect succeeds, else the side effect's failures.
        /// </summary>
        /// <param name="sideEffect">The asynchronous side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public async Task<Result<T>> Tap(Func<T, Task<Result>> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                return input;
            }

            var sideEffectResult = await sideEffect(input.Value).ConfigureAwait(false);
            return sideEffectResult.IsFailure
                ? sideEffectResult.Reshape<T>()
                : input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="Tap{T}(Result{T},Func{T,Result})" />
        public async Task<Result<T>> Tap(Func<T, Result> sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).Tap(sideEffect);

        /// <inheritdoc cref="Tap{T}(Result{T},Func{T,Task{Result}})" />
        public async Task<Result<T>> Tap(Func<T, Task<Result>> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .Tap(sideEffect)
                .ConfigureAwait(false);
    }

    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Performs a side effect on a successful input result and forwards the input result
        ///     when the side effect succeeds, else the side effect's failures.
        /// </summary>
        /// <param name="sideEffect">The side effect operation.</param>
        /// <returns>The forwarded input result, or the side effect's failures.</returns>
        public Result Tap(Func<Result> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                return input;
            }

            var sideEffectResult = sideEffect();
            return sideEffectResult.IsFailure
                ? sideEffectResult
                : input;
        }

        /// <summary>
        ///     Performs an asynchronous side effect on a successful input result and forwards the input
        ///     result when the side effect succeeds, else the side effect's failures.
        /// </summary>
        /// <param name="sideEffect">The asynchronous side effect operation.</param>
        /// <returns>The forwarded input result, or the side effect's failures.</returns>
        public async Task<Result> Tap(Func<Task<Result>> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                return input;
            }

            var sideEffectResult = await sideEffect().ConfigureAwait(false);
            return sideEffectResult.IsFailure
                ? sideEffectResult
                : input;
        }
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Tap(Result,Func{Result})" />
        public async Task<Result> Tap(Func<Result> sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).Tap(sideEffect);

        /// <inheritdoc cref="Tap(Result,Func{Task{Result}})" />
        public async Task<Result> Tap(Func<Task<Result>> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .Tap(sideEffect)
                .ConfigureAwait(false);
    }
}
