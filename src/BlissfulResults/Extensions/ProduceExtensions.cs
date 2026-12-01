namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that turn a non-generic <see cref="Result" /> into a <see cref="Result{T}" />
///     by attaching a value — handy right after a non-generic guard or <c>Tap</c>.
/// </summary>
public static class ProduceExtensions
{
    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Attaches a value to a successful input result. A failed input is forwarded.
        /// </summary>
        /// <typeparam name="T">Type of the value to attach.</typeparam>
        /// <param name="value">The value to attach.</param>
        /// <returns>A result carrying the value.</returns>
        public Result<T> Produce<T>(T value)
            => input.IsFailure
                ? input.Reshape<T>()
                : Result.Ok(value);

        /// <summary>
        ///     Attaches a value produced by the given factory to a successful input result. A failed input
        ///     is forwarded and the factory is not invoked.
        /// </summary>
        /// <typeparam name="T">Type of the value to attach.</typeparam>
        /// <param name="value">Produces the value to attach.</param>
        /// <returns>A result carrying the value.</returns>
        public Result<T> Produce<T>(Func<T> value)
            => input.IsFailure
                ? input.Reshape<T>()
                : Result.Ok(value());

        /// <summary>
        ///     Attaches the value of the given task to a successful input result. A failed input is
        ///     forwarded — the task is awaited either way, as it is already running.
        /// </summary>
        /// <typeparam name="T">Type of the value to attach.</typeparam>
        /// <param name="valueTask">The task yielding the value to attach.</param>
        /// <returns>A result carrying the value.</returns>
        public async Task<Result<T>> Produce<T>(Task<T> valueTask)
            => input.IsFailure
                ? input.Reshape<T>()
                : Result.Ok(await valueTask.ConfigureAwait(false));
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Produce{T}(Result,T)" />
        public async Task<Result<T>> Produce<T>(T value)
            => (await inputTask.ConfigureAwait(false)).Produce(value);

        /// <inheritdoc cref="Produce{T}(Result,Func{T})" />
        public async Task<Result<T>> Produce<T>(Func<T> value)
            => (await inputTask.ConfigureAwait(false)).Produce(value);

        /// <inheritdoc cref="Produce{T}(Result,Task{T})" />
        public async Task<Result<T>> Produce<T>(Task<T> valueTask)
            => await (await inputTask.ConfigureAwait(false))
                .Produce(valueTask)
                .ConfigureAwait(false);
    }
}
