namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run one of two may-fail side effects on a successful result depending
///     on a condition, and forward it, failing if the executed side effect fails.
/// </summary>
public static class TapIfElseExtensions
{
    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        // Synchronous condition

        /// <summary>
        ///     Performs one of two side effects on a successful input result depending on a condition
        ///     and forwards the input result, failing if the executed side effect fails.
        ///     A failed input is forwarded without executing either side effect.
        /// </summary>
        /// <param name="condition">The condition determining which side effect to execute.</param>
        /// <param name="ifTrue">The side effect executed when the condition evaluates to <c>true</c>.</param>
        /// <param name="ifFalse">The side effect executed when the condition evaluates to <c>false</c>.</param>
        /// <returns>The forwarded input result, failing if the executed side effect fails.</returns>
        public Result<T> TapIfElse(
            Func<T, bool> condition,
            Func<T, Result> ifTrue,
            Func<T, Result> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && condition(input.Value)
                ? input.Tap(ifTrue)
                : input.Tap(ifFalse);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Result> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && condition(input.Value)
                ? input.Tap(ifTrue)
                : await input
                    .Tap(ifFalse)
                    .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Result> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && condition(input.Value)
                ? await input
                    .Tap(ifTrue)
                    .ConfigureAwait(false)
                : input.Tap(ifFalse);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && condition(input.Value)
                ? await input
                    .Tap(ifTrue)
                    .ConfigureAwait(false)
                : await input
                    .Tap(ifFalse)
                    .ConfigureAwait(false);

        // Asynchronous condition

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Result> ifTrue,
            Func<T, Result> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && await condition(input.Value).ConfigureAwait(false)
                ? input.Tap(ifTrue)
                : input.Tap(ifFalse);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Result> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && await condition(input.Value).ConfigureAwait(false)
                ? input.Tap(ifTrue)
                : await input
                    .Tap(ifFalse)
                    .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Result> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && await condition(input.Value).ConfigureAwait(false)
                ? await input
                    .Tap(ifTrue)
                    .ConfigureAwait(false)
                : input.Tap(ifFalse);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => input.GuardNotNull(condition, ifTrue, ifFalse).IsSuccess && await condition(input.Value).ConfigureAwait(false)
                ? await input
                    .Tap(ifTrue)
                    .ConfigureAwait(false)
                : await input
                    .Tap(ifFalse)
                    .ConfigureAwait(false);
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        // Synchronous condition

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Result> ifTrue,
            Func<T, Result> ifFalse)
            => (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false)).TapIfElse(condition, ifTrue, ifFalse);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Result> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Result> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, bool> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        // Asynchronous condition

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Result> ifTrue,
            Func<T, Result> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Result> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Result> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
        public async Task<Result<T>> TapIfElse(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> ifTrue,
            Func<T, Task<Result>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .TapIfElse(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);
    }
}
