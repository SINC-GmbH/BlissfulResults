namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a may-fail side effect on a successful result when a condition is
///     met, and forward it, failing if the executed side effect fails.
/// </summary>
/// <remarks>
///     Every overload is <see cref="TapIfElseExtensions.TapIfElse{T}(Result{T},Func{T,bool},Func{T,Result},Func{T,Result})" />
///     with a no-op else branch.
/// </remarks>
public static class TapIfExtensions
{
    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a side effect on a successful input result when it satisfies a condition.
        ///     It forwards the input result when the side effect succeeds or the condition is not met,
        ///     else the side effect's failures.
        /// </summary>
        /// <param name="condition">The condition which determines whether the side effect shall be executed.</param>
        /// <param name="sideEffect">The side effect operation.</param>
        /// <returns>A result with the same generic parameter.</returns>
        public Result<T> TapIf(
            Func<T, bool> condition,
            Func<T, Result> sideEffect)
            => input
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Result{T},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, bool> condition,
            Func<T, Task<Result>> sideEffect)
            => input
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Result{T},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, Task<bool>> condition,
            Func<T, Result> sideEffect)
            => input
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Result{T},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> sideEffect)
            => input
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="TapIf{T}(Result{T},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, bool> condition,
            Func<T, Result> sideEffect)
            => inputTask
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Task{Result{T}},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, bool> condition,
            Func<T, Task<Result>> sideEffect)
            => inputTask
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Task{Result{T}},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, Task<bool>> condition,
            Func<T, Result> sideEffect)
            => inputTask
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());

        /// <inheritdoc cref="TapIf{T}(Task{Result{T}},Func{T,bool},Func{T,Result})" />
        public Task<Result<T>> TapIf(
            Func<T, Task<bool>> condition,
            Func<T, Task<Result>> sideEffect)
            => inputTask
                .GuardNotNull(condition, sideEffect)
                .TapIfElse(condition, sideEffect, _ => Result.Ok());
    }
}
