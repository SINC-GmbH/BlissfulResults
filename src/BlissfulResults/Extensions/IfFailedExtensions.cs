namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that run a side effect on a failed result and forward the failure unchanged
///     — the mirror of the <c>Do</c> family.
/// </summary>
/// <remarks>
///     The side effect cannot rescue the result. It is meant for logging, metrics and the like, so it
///     returns nothing: a failure that reaches <c>IfFailed</c> stays a failure.
/// </remarks>
public static class IfFailedExtensions
{
    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Performs a side effect on a failed input result and forwards it unchanged.
        /// </summary>
        /// <param name="sideEffect">The side effect operation, receiving the failures.</param>
        /// <returns>The input result.</returns>
        public Result IfFailed(Action<IReadOnlyList<Failure>> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                sideEffect(input.Failures);
            }

            return input;
        }

        /// <summary>
        ///     Performs an asynchronous side effect on a failed input result and forwards it unchanged.
        /// </summary>
        /// <param name="sideEffect">The asynchronous side effect operation, receiving the failures.</param>
        /// <returns>The input result.</returns>
        public async Task<Result> IfFailed(Func<IReadOnlyList<Failure>, Task> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                await sideEffect(input.Failures).ConfigureAwait(false);
            }

            return input;
        }
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="IfFailed(Result,Action{IReadOnlyList{Failure}})" />
        public async Task<Result> IfFailed(Action<IReadOnlyList<Failure>> sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).IfFailed(sideEffect);

        /// <inheritdoc cref="IfFailed(Result,Func{IReadOnlyList{Failure},Task})" />
        public async Task<Result> IfFailed(Func<IReadOnlyList<Failure>, Task> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .IfFailed(sideEffect)
                .ConfigureAwait(false);
    }

    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<T>(Result<T> input)
    {
        /// <summary>
        ///     Performs a side effect on a failed input result and forwards it unchanged.
        /// </summary>
        /// <param name="sideEffect">The side effect operation, receiving the failures.</param>
        /// <returns>The input result.</returns>
        public Result<T> IfFailed(Action<IReadOnlyList<Failure>> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                sideEffect(input.Failures);
            }

            return input;
        }

        /// <summary>
        ///     Performs an asynchronous side effect on a failed input result and forwards it unchanged.
        /// </summary>
        /// <param name="sideEffect">The asynchronous side effect operation, receiving the failures.</param>
        /// <returns>The input result.</returns>
        public async Task<Result<T>> IfFailed(Func<IReadOnlyList<Failure>, Task> sideEffect)
        {
            input.GuardNotNull(sideEffect);

            if (input.IsFailure)
            {
                await sideEffect(input.Failures).ConfigureAwait(false);
            }

            return input;
        }
    }

    extension<T>(Task<Result<T>> inputTask)
    {
        /// <inheritdoc cref="IfFailed{T}(Result{T},Action{IReadOnlyList{Failure}})" />
        public async Task<Result<T>> IfFailed(Action<IReadOnlyList<Failure>> sideEffect)
            => (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false)).IfFailed(sideEffect);

        /// <inheritdoc cref="IfFailed{T}(Result{T},Func{IReadOnlyList{Failure},Task})" />
        public async Task<Result<T>> IfFailed(Func<IReadOnlyList<Failure>, Task> sideEffect)
            => await (await inputTask.GuardNotNull(sideEffect).ConfigureAwait(false))
                .IfFailed(sideEffect)
                .ConfigureAwait(false);
    }
}
