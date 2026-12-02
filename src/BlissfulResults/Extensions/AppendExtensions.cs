namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that append a value produced from a successful result to that result,
///     yielding a tuple — so the original value survives alongside the newly derived one.
/// </summary>
public static class AppendExtensions
{
    /// <typeparam name="TExisting">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TExisting>(Result<TExisting> input)
    {
        /// <summary>
        ///     Appends a value produced by the given function to the value of a successful input result,
        ///     producing a tuple. A failed input is forwarded.
        /// </summary>
        /// <typeparam name="TNew">Type of the value produced by the function.</typeparam>
        /// <param name="function">Produces the second entry of the tuple.</param>
        /// <returns>A result holding a tuple of both values.</returns>
        public Result<(TExisting PassedThrough, TNew Produced)> Append<TNew>(Func<TExisting, TNew> function)
            => input
                .GuardNotNull(function)
                .Map(value => (value, function(value)));

        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,TNew})" />
        public Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(
            Func<TExisting, Task<TNew>> function)
            => input
                .GuardNotNull(function)
                .Map(async value => (value, await function(value).ConfigureAwait(false)));

        /// <summary>
        ///     Appends a value produced by the given may-fail function to the value of a successful input
        ///     result, producing a tuple. A failed input is forwarded, and a failing function fails the
        ///     chain.
        /// </summary>
        /// <typeparam name="TNew">Type of the value produced by the function.</typeparam>
        /// <param name="function">Produces the second entry of the tuple, or a failure.</param>
        /// <returns>A result holding a tuple of both values.</returns>
        public Result<(TExisting PassedThrough, TNew Produced)> Append<TNew>(Func<TExisting, Result<TNew>> function)
        {
            input.GuardNotNull(function);

            if (input.IsFailure)
            {
                return input.Reshape<(TExisting, TNew)>();
            }

            var produced = function(input.Value);
            return produced.IsFailure
                ? produced.Reshape<(TExisting, TNew)>()
                : Result.Ok((input.Value, produced.Value));
        }

        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,Result{TNew}})" />
        public async Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(
            Func<TExisting, Task<Result<TNew>>> function)
        {
            input.GuardNotNull(function);

            if (input.IsFailure)
            {
                return input.Reshape<(TExisting, TNew)>();
            }

            var produced = await function(input.Value).ConfigureAwait(false);
            return produced.IsFailure
                ? produced.Reshape<(TExisting, TNew)>()
                : Result.Ok((input.Value, produced.Value));
        }
    }

    extension<TExisting>(Task<Result<TExisting>> inputTask)
    {
        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,TNew})" />
        public Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(Func<TExisting, TNew> function)
            => inputTask
                .GuardNotNull(function)
                .Map(value => (value, function(value)));

        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,TNew})" />
        public Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(
            Func<TExisting, Task<TNew>> function)
            => inputTask
                .GuardNotNull(function)
                .Map(async value => (value, await function(value).ConfigureAwait(false)));

        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,Result{TNew}})" />
        public async Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(
            Func<TExisting, Result<TNew>> function)
            => (await inputTask.GuardNotNull(function).ConfigureAwait(false)).Append(function);

        /// <inheritdoc cref="Append{TExisting,TNew}(Result{TExisting},Func{TExisting,Result{TNew}})" />
        public async Task<Result<(TExisting PassedThrough, TNew Produced)>> Append<TNew>(
            Func<TExisting, Task<Result<TNew>>> function)
            => await (await inputTask.GuardNotNull(function).ConfigureAwait(false))
                .Append(function)
                .ConfigureAwait(false);
    }
}
