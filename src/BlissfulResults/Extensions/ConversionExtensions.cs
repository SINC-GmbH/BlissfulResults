namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that move between <see cref="Result" /> and <see cref="Result{T}" /> across
///     a <see cref="Task" />.
/// </summary>
/// <remarks>
///     The synchronous conversion is on the type itself — <see cref="Result{T}.DropValue()" />. This is
///     the overload for an awaited receiver. Re-shaping a failed result, which throws on the success
///     track, is opt-in through <c>BlissfulResults.CanThrow</c>.
/// </remarks>
public static class ConversionExtensions
{
    /// <typeparam name="TInput">Generic type of the input result.</typeparam>
    /// <param name="inputTask">The task yielding the input result.</param>
    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <summary>
        ///     Drops the value of an awaited result, keeping only success or failure.
        /// </summary>
        /// <returns>The non-generic result.</returns>
        public async Task<Result> DropValue()
            => (await inputTask.GuardNotNull().ConfigureAwait(false)).DropValue();
    }
}
