namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that unwrap a nested result into a single result.
/// </summary>
public static class FlattenExtensions
{
    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="result">The nested input result.</param>
    extension<T>(Result<Result<T>> result)
    {
        /// <summary>
        ///     Unwraps the inner result of a nested result.
        /// </summary>
        /// <returns>The inner result.</returns>
        public Result<T> Flatten()
            => result.GuardNotNull().IsSuccess
                ? result.Value
                : result.Reshape<T>();
    }

    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="result">The nested input result.</param>
    extension<T>(Result<Task<Result<T>>> result)
    {
        /// <summary>
        ///     Unwraps the inner task yielding a result.
        /// </summary>
        /// <returns>The inner result.</returns>
        public async Task<Result<T>> Flatten()
            => result.GuardNotNull().IsSuccess
                ? await result.Value.ConfigureAwait(false)
                : result.Reshape<T>();
    }

    extension<T>(Task<Result<Result<T>>> resultTask)
    {
        /// <inheritdoc cref="Flatten{T}(Result{Result{T}})" />
        public async Task<Result<T>> Flatten()
            => (await resultTask.GuardNotNull().ConfigureAwait(false)).Flatten();
    }

    extension<T>(Task<Result<Task<Result<T>>>> resultTask)
    {
        /// <inheritdoc cref="Flatten{T}(Result{Task{Result{T}}})" />
        public async Task<Result<T>> Flatten()
            => await (await resultTask.GuardNotNull().ConfigureAwait(false))
                .Flatten()
                .ConfigureAwait(false);
    }
}
