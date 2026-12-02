namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that map the value of a successful result to another value, forwarding the
///     failures of a failed one.
/// </summary>
public static class MapExtensions
{
    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TInput>(Result<TInput> input)
    {
        /// <summary>
        ///     Maps the value of a successful result.
        /// </summary>
        /// <typeparam name="TTarget">Generic type of the target result.</typeparam>
        /// <param name="map">The mapping delegate.</param>
        /// <returns>A result of the target generic type.</returns>
        public Result<TTarget> Map<TTarget>(Func<TInput, TTarget> map)
            => input.GuardNotNull(map).IsFailure
                ? input.Reshape<TTarget>()
                : Result.Ok(map(input.Value));

        /// <summary>
        ///     Maps the value of a successful result with an asynchronous mapping delegate.
        /// </summary>
        /// <typeparam name="TTarget">Generic type of the target result.</typeparam>
        /// <param name="map">The mapping delegate yielding the output value.</param>
        /// <returns>A result of the target generic type.</returns>
        public async Task<Result<TTarget>> Map<TTarget>(Func<TInput, Task<TTarget>> map)
            => input.GuardNotNull(map).IsFailure
                ? input.Reshape<TTarget>()
                : Result.Ok(await map(input.Value).ConfigureAwait(false));
    }

    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <inheritdoc cref="Map{TInput,TTarget}(Result{TInput},Func{TInput,TTarget})" />
        public async Task<Result<TTarget>> Map<TTarget>(Func<TInput, TTarget> map)
            => (await inputTask.GuardNotNull(map).ConfigureAwait(false)).Map(map);

        /// <inheritdoc cref="Map{TInput,TTarget}(Result{TInput},Func{TInput,Task{TTarget}})" />
        public async Task<Result<TTarget>> Map<TTarget>(Func<TInput, Task<TTarget>> map)
            => await (await inputTask.GuardNotNull(map).ConfigureAwait(false))
                .Map(map)
                .ConfigureAwait(false);
    }
}
