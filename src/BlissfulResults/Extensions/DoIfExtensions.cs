namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a side effect which cannot fail on a successful result when a
///     condition is met, and forward the input result.
/// </summary>
public static class DoIfExtensions
{
    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a safe side effect on a successful input result when it satisfies a condition and
        ///     forwards the input result. The side effect can't fail and therefore does not return a
        ///     <see cref="Result" />.
        /// </summary>
        /// <param name="condition">The condition which determines whether the side effect shall be executed.</param>
        /// <param name="sideEffect">The side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public Result<T> DoIf(
            Func<T, bool> condition,
            Action<T> sideEffect)
        {
            input.GuardNotNull(condition, sideEffect);

            if (input.IsSuccess && condition(input.Value))
            {
                sideEffect(input.Value);
            }

            return input;
        }

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, bool> condition,
            Func<T, Task> sideEffect)
        {
            input.GuardNotNull(condition, sideEffect);

            if (input.IsSuccess && condition(input.Value))
            {
                await sideEffect(input.Value).ConfigureAwait(false);
            }

            return input;
        }

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, Task<bool>> condition,
            Action<T> sideEffect)
        {
            input.GuardNotNull(condition, sideEffect);

            if (input.IsSuccess && await condition(input.Value).ConfigureAwait(false))
            {
                sideEffect(input.Value);
            }

            return input;
        }

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, Task<bool>> condition,
            Func<T, Task> sideEffect)
        {
            input.GuardNotNull(condition, sideEffect);

            if (input.IsSuccess && await condition(input.Value).ConfigureAwait(false))
            {
                await sideEffect(input.Value).ConfigureAwait(false);
            }

            return input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, bool> condition,
            Action<T> sideEffect)
            => (await inputTask.GuardNotNull(condition, sideEffect).ConfigureAwait(false)).DoIf(condition, sideEffect);

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, bool> condition,
            Func<T, Task> sideEffect)
            => await (await inputTask.GuardNotNull(condition, sideEffect).ConfigureAwait(false))
                .DoIf(condition, sideEffect)
                .ConfigureAwait(false);

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, Task<bool>> condition,
            Action<T> sideEffect)
            => await (await inputTask.GuardNotNull(condition, sideEffect).ConfigureAwait(false))
                .DoIf(condition, sideEffect)
                .ConfigureAwait(false);

        /// <inheritdoc cref="DoIf{T}(Result{T},Func{T,bool},Action{T})" />
        public async Task<Result<T>> DoIf(
            Func<T, Task<bool>> condition,
            Func<T, Task> sideEffect)
            => await (await inputTask.GuardNotNull(condition, sideEffect).ConfigureAwait(false))
                .DoIf(condition, sideEffect)
                .ConfigureAwait(false);
    }
}
