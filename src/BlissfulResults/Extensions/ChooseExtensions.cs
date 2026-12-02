namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that bind to one of two branches depending on a condition on the value — an
///     <c>if</c>/<c>else</c> over the success track that keeps both branches on the rails.
/// </summary>
public static class ChooseExtensions
{
    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="input">The input result.</param>
    extension<TInput>(Result<TInput> input)
    {
        /// <summary>
        ///     Binds a successful input result to one of two branches, depending on a condition on its
        ///     value. A failed input is forwarded and neither branch runs.
        /// </summary>
        /// <typeparam name="TTarget">Generic type of the target result.</typeparam>
        /// <param name="condition">The condition determining which branch to take.</param>
        /// <param name="ifTrue">The branch taken when the condition evaluates to <c>true</c>.</param>
        /// <param name="ifFalse">The branch taken when the condition evaluates to <c>false</c>.</param>
        /// <returns>The result of the branch that was taken.</returns>
        public Result<TTarget> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return condition(input.Value)
                ? ifTrue(input.Value)
                : ifFalse(input.Value);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return condition(input.Value)
                ? ifTrue(input.Value)
                : await ifFalse(input.Value).ConfigureAwait(false);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return condition(input.Value)
                ? await ifTrue(input.Value).ConfigureAwait(false)
                : ifFalse(input.Value);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return condition(input.Value)
                ? await ifTrue(input.Value).ConfigureAwait(false)
                : await ifFalse(input.Value).ConfigureAwait(false);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return await condition(input.Value).ConfigureAwait(false)
                ? ifTrue(input.Value)
                : ifFalse(input.Value);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return await condition(input.Value).ConfigureAwait(false)
                ? ifTrue(input.Value)
                : await ifFalse(input.Value).ConfigureAwait(false);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return await condition(input.Value).ConfigureAwait(false)
                ? await ifTrue(input.Value).ConfigureAwait(false)
                : ifFalse(input.Value);
        }

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
        {
            input.GuardNotNull(condition, ifTrue, ifFalse);

            if (input.IsFailure)
            {
                return input.Reshape<TTarget>();
            }

            return await condition(input.Value).ConfigureAwait(false)
                ? await ifTrue(input.Value).ConfigureAwait(false)
                : await ifFalse(input.Value).ConfigureAwait(false);
        }
    }

    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
            => (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false)).Choose(condition, ifTrue, ifFalse);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, bool> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Result<TTarget>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Result<TTarget>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);

        /// <inheritdoc cref="Choose{TInput,TTarget}(Result{TInput},Func{TInput,bool},Func{TInput,Result{TTarget}},Func{TInput,Result{TTarget}})" />
        public async Task<Result<TTarget>> Choose<TTarget>(
            Func<TInput, Task<bool>> condition,
            Func<TInput, Task<Result<TTarget>>> ifTrue,
            Func<TInput, Task<Result<TTarget>>> ifFalse)
            => await (await inputTask.GuardNotNull(condition, ifTrue, ifFalse).ConfigureAwait(false))
                .Choose(condition, ifTrue, ifFalse)
                .ConfigureAwait(false);
    }
}
