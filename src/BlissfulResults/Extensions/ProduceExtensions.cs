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
        ///     Attaches a value produced by the given factory to a successful input result. A failed input
        ///     is forwarded and the factory is not invoked.
        /// </summary>
        /// <typeparam name="T">Type of the value to attach.</typeparam>
        /// <param name="value">Produces the value to attach.</param>
        /// <returns>A result carrying the value.</returns>
        public Result<T> Produce<T>(Func<T> value)
            => input.GuardNotNull(value).IsFailure
                ? input.Reshape<T>()
                : Result.Ok(value());

        /// <summary>
        ///     Attaches a value produced by the given asynchronous factory to a successful input result. A
        ///     failed input is forwarded and the factory is not invoked.
        /// </summary>
        /// <typeparam name="T">Type of the value to attach.</typeparam>
        /// <param name="value">Produces the value to attach.</param>
        /// <returns>A result carrying the value.</returns>
        public async Task<Result<T>> Produce<T>(Func<Task<T>> value)
            => input.GuardNotNull(value).IsFailure
                ? input.Reshape<T>()
                : Result.Ok(await value().ConfigureAwait(false));
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Produce{T}(Result,Func{T})" />
        public async Task<Result<T>> Produce<T>(Func<T> value)
            => (await inputTask.GuardNotNull(value).ConfigureAwait(false)).Produce(value);

        /// <inheritdoc cref="Produce{T}(Result,Func{Task{T}})" />
        public async Task<Result<T>> Produce<T>(Func<Task<T>> value)
            => await (await inputTask.GuardNotNull(value).ConfigureAwait(false))
                .Produce(value)
                .ConfigureAwait(false);
    }
}
