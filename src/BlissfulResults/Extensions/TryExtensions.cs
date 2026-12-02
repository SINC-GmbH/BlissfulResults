namespace BlissfulResults.Extensions;

/// <summary>
///     Static extension members on <see cref="Result" /> that run code which may throw, and turn a
///     thrown exception into a failure.
/// </summary>
public static class TryExtensions
{
    extension(Result)
    {
        /// <summary>
        ///     Runs an action that may throw, and turns a thrown exception into a failure.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="onException">Maps a thrown exception to the failure to fail with.</param>
        /// <returns>A successful result, or the mapped failure.</returns>
        /// <exception cref="OperationCanceledException">
        ///     Rethrown, not turned into a failure: cancellation is the caller asking to stop, not the
        ///     operation going wrong.
        /// </exception>
        /// <remarks>
        ///     There is deliberately no overload without <paramref name="onException" />: every failure
        ///     states an error code, and only the caller knows which one this is.
        /// </remarks>
        public static Result Try(Action action, Func<Exception, Failure> onException)
        {
            action.GuardNotNull(onException);

            try
            {
                action();
                return Result.Ok();
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result.Fail(onException(exception));
            }
        }

        /// <summary>
        ///     Runs a function that may throw, and turns a thrown exception into a failure.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="function">The function.</param>
        /// <param name="onException">Maps a thrown exception to the failure to fail with.</param>
        /// <returns>The function's value, or the mapped failure.</returns>
        /// <exception cref="OperationCanceledException">
        ///     Rethrown, not turned into a failure: cancellation is the caller asking to stop, not the
        ///     operation going wrong.
        /// </exception>
        public static Result<T> Try<T>(Func<T> function, Func<Exception, Failure> onException)
        {
            function.GuardNotNull(onException);

            try
            {
                return Result.Ok(function());
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result.Fail<T>(onException(exception));
            }
        }

        /// <summary>
        ///     Awaits an operation that may throw, and turns a thrown exception into a failure.
        /// </summary>
        /// <param name="operation">The operation.</param>
        /// <param name="onException">Maps a thrown exception to the failure to fail with.</param>
        /// <returns>A successful result, or the mapped failure.</returns>
        /// <exception cref="OperationCanceledException">
        ///     Rethrown, not turned into a failure: cancellation is the caller asking to stop, not the
        ///     operation going wrong.
        /// </exception>
        public static async Task<Result> Try(Func<Task> operation, Func<Exception, Failure> onException)
        {
            operation.GuardNotNull(onException);

            try
            {
                await operation().ConfigureAwait(false);
                return Result.Ok();
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result.Fail(onException(exception));
            }
        }

        /// <summary>
        ///     Awaits an operation that may throw, and turns a thrown exception into a failure.
        /// </summary>
        /// <typeparam name="T">The type of the value.</typeparam>
        /// <param name="operation">The operation.</param>
        /// <param name="onException">Maps a thrown exception to the failure to fail with.</param>
        /// <returns>The operation's value, or the mapped failure.</returns>
        /// <exception cref="OperationCanceledException">
        ///     Rethrown, not turned into a failure: cancellation is the caller asking to stop, not the
        ///     operation going wrong.
        /// </exception>
        public static async Task<Result<T>> Try<T>(
            Func<Task<T>> operation,
            Func<Exception, Failure> onException)
        {
            operation.GuardNotNull(onException);

            try
            {
                return Result.Ok(await operation().ConfigureAwait(false));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Result.Fail<T>(onException(exception));
            }
        }
    }
}
