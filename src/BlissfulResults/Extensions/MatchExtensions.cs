namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that leave the rails: take the one branch that applies and return a plain
///     value.
/// </summary>
/// <remarks>
///     This is the safe way off the rails — the value is only ever handed to the success branch. The
///     boundary of a pipeline (the controller, the consumer, the top of the handler) is where it
///     belongs.
/// </remarks>
public static class MatchExtensions
{
    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Takes the branch that applies to the input result.
        /// </summary>
        /// <typeparam name="TOut">The type to produce.</typeparam>
        /// <param name="onSuccess">Runs on the success track.</param>
        /// <param name="onFailure">Runs on the failure track, with every failure.</param>
        /// <returns>Whatever the branch that ran produced.</returns>
        public TOut Match<TOut>(
            Func<TOut> onSuccess,
            Func<IReadOnlyList<Failure>, TOut> onFailure)
            => input.GuardNotNull(onSuccess, onFailure).IsSuccess
                ? onSuccess()
                : onFailure(input.Failures);

        /// <summary>
        ///     Takes the branch that applies to the input result, with asynchronous branches.
        /// </summary>
        /// <typeparam name="TOut">The type to produce.</typeparam>
        /// <param name="onSuccess">Runs on the success track.</param>
        /// <param name="onFailure">Runs on the failure track, with every failure.</param>
        /// <returns>Whatever the branch that ran produced.</returns>
        public async Task<TOut> Match<TOut>(
            Func<Task<TOut>> onSuccess,
            Func<IReadOnlyList<Failure>, Task<TOut>> onFailure)
            => await (input.GuardNotNull(onSuccess, onFailure).IsSuccess
                    ? onSuccess()
                    : onFailure(input.Failures))
                .ConfigureAwait(false);
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Match{TOut}(Result,Func{TOut},Func{IReadOnlyList{Failure},TOut})" />
        public async Task<TOut> Match<TOut>(
            Func<TOut> onSuccess,
            Func<IReadOnlyList<Failure>, TOut> onFailure)
            => (await inputTask.GuardNotNull(onSuccess, onFailure).ConfigureAwait(false)).Match(onSuccess, onFailure);

        /// <inheritdoc cref="Match{TOut}(Result,Func{Task{TOut}},Func{IReadOnlyList{Failure},Task{TOut}})" />
        public async Task<TOut> Match<TOut>(
            Func<Task<TOut>> onSuccess,
            Func<IReadOnlyList<Failure>, Task<TOut>> onFailure)
            => await (await inputTask.GuardNotNull(onSuccess, onFailure).ConfigureAwait(false))
                .Match(onSuccess, onFailure)
                .ConfigureAwait(false);
    }

    /// <typeparam name="T">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Takes the branch that applies to the input result.
        /// </summary>
        /// <typeparam name="TOut">The type to produce.</typeparam>
        /// <param name="onSuccess">Runs on the success track, with the value.</param>
        /// <param name="onFailure">Runs on the failure track, with every failure.</param>
        /// <returns>Whatever the branch that ran produced.</returns>
        public TOut Match<TOut>(
            Func<T, TOut> onSuccess,
            Func<IReadOnlyList<Failure>, TOut> onFailure)
            => input.GuardNotNull(onSuccess, onFailure).IsSuccess
                ? onSuccess(input.Value)
                : onFailure(input.Failures);

        /// <summary>
        ///     Takes the branch that applies to the input result, with asynchronous branches.
        /// </summary>
        /// <typeparam name="TOut">The type to produce.</typeparam>
        /// <param name="onSuccess">Runs on the success track, with the value.</param>
        /// <param name="onFailure">Runs on the failure track, with every failure.</param>
        /// <returns>Whatever the branch that ran produced.</returns>
        public async Task<TOut> Match<TOut>(
            Func<T, Task<TOut>> onSuccess,
            Func<IReadOnlyList<Failure>, Task<TOut>> onFailure)
            => await (input.GuardNotNull(onSuccess, onFailure).IsSuccess
                    ? onSuccess(input.Value)
                    : onFailure(input.Failures))
                .ConfigureAwait(false);
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="Match{T,TOut}(Result{T},Func{T,TOut},Func{IReadOnlyList{Failure},TOut})" />
        public async Task<TOut> Match<TOut>(
            Func<T, TOut> onSuccess,
            Func<IReadOnlyList<Failure>, TOut> onFailure)
            => (await inputTask.GuardNotNull(onSuccess, onFailure).ConfigureAwait(false)).Match(onSuccess, onFailure);

        /// <inheritdoc cref="Match{T,TOut}(Result{T},Func{T,Task{TOut}},Func{IReadOnlyList{Failure},Task{TOut}})" />
        public async Task<TOut> Match<TOut>(
            Func<T, Task<TOut>> onSuccess,
            Func<IReadOnlyList<Failure>, Task<TOut>> onFailure)
            => await (await inputTask.GuardNotNull(onSuccess, onFailure).ConfigureAwait(false))
                .Match(onSuccess, onFailure)
                .ConfigureAwait(false);
    }
}
