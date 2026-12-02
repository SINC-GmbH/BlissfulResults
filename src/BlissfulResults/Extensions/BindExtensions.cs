namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that continue a successful result with the next may-fail step — the monadic
///     bind, and the workhorse of a pipeline.
/// </summary>
public static class BindExtensions
{
    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TInput>(Result<TInput> input)
    {
        /// <summary>
        ///     Continues a successful input result with the next step, forwarding the failures of a failed
        ///     one without running the step.
        /// </summary>
        /// <typeparam name="TTarget">Generic type of the target result.</typeparam>
        /// <param name="next">The next step.</param>
        /// <returns>The result of the next step, or the forwarded failures.</returns>
        public Result<TTarget> Bind<TTarget>(Func<TInput, Result<TTarget>> next)
            => input.GuardNotNull(next).IsFailure
                ? input.Reshape<TTarget>()
                : next(input.Value);

        /// <inheritdoc cref="Bind{TInput,TTarget}(Result{TInput},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<TInput, Task<Result<TTarget>>> next)
            => input.GuardNotNull(next).IsFailure
                ? input.Reshape<TTarget>()
                : await next(input.Value).ConfigureAwait(false);

        /// <summary>
        ///     Continues a successful input result with the next step, dropping the value and forwarding
        ///     the failures of a failed input without running the step.
        /// </summary>
        /// <param name="next">The next step.</param>
        /// <returns>The result of the next step, or the forwarded failures.</returns>
        public Result Bind(Func<TInput, Result> next)
            => input.GuardNotNull(next).IsFailure
                ? input.DropValue()
                : next(input.Value);

        /// <inheritdoc cref="Bind{TInput}(Result{TInput},Func{TInput,Result})" />
        public async Task<Result> Bind(Func<TInput, Task<Result>> next)
            => input.GuardNotNull(next).IsFailure
                ? input.DropValue()
                : await next(input.Value).ConfigureAwait(false);
    }

    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <inheritdoc cref="Bind{TInput,TTarget}(Result{TInput},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<TInput, Result<TTarget>> next)
            => (await inputTask.GuardNotNull(next).ConfigureAwait(false)).Bind(next);

        /// <inheritdoc cref="Bind{TInput,TTarget}(Result{TInput},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<TInput, Task<Result<TTarget>>> next)
            => await (await inputTask.GuardNotNull(next).ConfigureAwait(false))
                .Bind(next)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Bind{TInput}(Result{TInput},Func{TInput,Result})" />
        public async Task<Result> Bind(Func<TInput, Result> next)
            => (await inputTask.GuardNotNull(next).ConfigureAwait(false)).Bind(next);

        /// <inheritdoc cref="Bind{TInput}(Result{TInput},Func{TInput,Result})" />
        public async Task<Result> Bind(Func<TInput, Task<Result>> next)
            => await (await inputTask.GuardNotNull(next).ConfigureAwait(false))
                .Bind(next)
                .ConfigureAwait(false);
    }

    /// <param name="input">The input result.</param>
    extension(Result input)
    {
        /// <summary>
        ///     Continues a successful input result with the next step, forwarding the failures of a failed
        ///     one without running the step.
        /// </summary>
        /// <param name="next">The next step.</param>
        /// <returns>The result of the next step, or the forwarded failures.</returns>
        public Result Bind(Func<Result> next)
            => input.GuardNotNull(next).IsFailure
                ? input
                : next();

        /// <inheritdoc cref="Bind(Result,Func{Result})" />
        public async Task<Result> Bind(Func<Task<Result>> next)
            => input.GuardNotNull(next).IsFailure
                ? input
                : await next().ConfigureAwait(false);

        /// <summary>
        ///     Continues a successful input result with the next step, which produces a value.
        ///     The failures of a failed input are forwarded without running the step.
        /// </summary>
        /// <typeparam name="TTarget">Generic type of the target result.</typeparam>
        /// <param name="next">The next step.</param>
        /// <returns>The result of the next step, or the forwarded failures.</returns>
        public Result<TTarget> Bind<TTarget>(Func<Result<TTarget>> next)
            => input.GuardNotNull(next).IsFailure
                ? input.Reshape<TTarget>()
                : next();

        /// <inheritdoc cref="Bind{TTarget}(Result,Func{Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<Task<Result<TTarget>>> next)
            => input.GuardNotNull(next).IsFailure
                ? input.Reshape<TTarget>()
                : await next().ConfigureAwait(false);
    }

    extension(Task<Result> inputTask)
    {
        /// <inheritdoc cref="Bind(Result,Func{Result})" />
        public async Task<Result> Bind(Func<Result> next)
            => (await inputTask.GuardNotNull(next).ConfigureAwait(false)).Bind(next);

        /// <inheritdoc cref="Bind(Result,Func{Result})" />
        public async Task<Result> Bind(Func<Task<Result>> next)
            => await (await inputTask.GuardNotNull(next).ConfigureAwait(false))
                .Bind(next)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Bind{TTarget}(Result,Func{Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<Result<TTarget>> next)
            => (await inputTask.GuardNotNull(next).ConfigureAwait(false)).Bind(next);

        /// <inheritdoc cref="Bind{TTarget}(Result,Func{Result{TTarget}})" />
        public async Task<Result<TTarget>> Bind<TTarget>(Func<Task<Result<TTarget>>> next)
            => await (await inputTask.GuardNotNull(next).ConfigureAwait(false))
                .Bind(next)
                .ConfigureAwait(false);
    }
}
