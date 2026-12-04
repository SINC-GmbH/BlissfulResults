namespace BlissfulResults.CanThrow;

/// <summary>
///     The operations that only make sense on one track and throw on the other. Importing this
///     namespace is the opt-out from the safe API: every member here can throw.
/// </summary>
public static class CanThrowExtensions
{
    extension<T>(Result<T> result)
    {
        /// <summary>
        ///     The value.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        ///     Thrown on the failure track. Check <see cref="ResultBase.IsSuccess" /> first, or stay
        ///     inside the combinators.
        /// </exception>
        public T Value
            => result.GuardNotNull().Value;

        /// <summary>
        ///     Re-shapes this failed result to one of another value type, carrying the same failures.
        /// </summary>
        /// <typeparam name="TNew">The value type to re-shape to.</typeparam>
        /// <returns>The failed result.</returns>
        /// <exception cref="InvalidOperationException">
        ///     Thrown on the success track: re-shaping a value is <c>Map</c>'s job, not this one's.
        /// </exception>
        public Result<TNew> Reshape<TNew>()
            => result
                .GuardNotNull()
                .Reshape<TNew>();
    }

    extension(Result result)
    {
        /// <summary>
        ///     Re-shapes this failed result to one of the given value type, carrying the same failures.
        /// </summary>
        /// <typeparam name="T">The value type to re-shape to.</typeparam>
        /// <returns>The failed result.</returns>
        /// <exception cref="InvalidOperationException">
        ///     Thrown on the success track: a successful result has no value of type
        ///     <typeparamref name="T" /> to offer, so <c>Produce</c> is what you want instead.
        /// </exception>
        public Result<T> Reshape<T>()
            => result
                .GuardNotNull()
                .Reshape<T>();
    }

    extension<TInput>(Task<Result<TInput>> inputTask)
    {
        /// <summary>
        ///     Re-shapes an awaited failed result to one of another value type, carrying the same failures.
        /// </summary>
        /// <typeparam name="TTarget">The value type to re-shape to.</typeparam>
        /// <returns>The failed result.</returns>
        /// <exception cref="InvalidOperationException">
        ///     Thrown on the success track: re-shaping a value is <c>Map</c>'s job, not this one's.
        /// </exception>
        public async Task<Result<TTarget>> Reshape<TTarget>()
            => (await inputTask.GuardNotNull().ConfigureAwait(false)).Reshape<TTarget>();
    }

    extension(Result)
    {
        /// <summary>
        ///     A failed result carrying the failures of a collection.
        /// </summary>
        /// <param name="failures">The failures. Must not be empty.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ArgumentException">
        ///     Thrown when <paramref name="failures" /> is empty or contains <c>null</c>. List the
        ///     failures as arguments instead to have the compiler rule out the empty case.
        /// </exception>
        public static Result Fail(IEnumerable<Failure> failures)
            => Result.FromFailures(Result.Materialize(failures));

        /// <summary>
        ///     A failed result of the given value type, carrying the failures of a collection.
        /// </summary>
        /// <typeparam name="T">The value type the result would have carried.</typeparam>
        /// <param name="failures">The failures. Must not be empty.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ArgumentException">
        ///     Thrown when <paramref name="failures" /> is empty or contains <c>null</c>. List the
        ///     failures as arguments instead to have the compiler rule out the empty case.
        /// </exception>
        public static Result<T> Fail<T>(IEnumerable<Failure> failures)
            => Result<T>.Fail(Result.Materialize(failures));
    }

    extension(Aggregators)
    {
        /// <summary>
        ///     Takes the single value, or nothing when there is none — and throws when several
        ///     failures disagree.
        /// </summary>
        /// <remarks>
        ///     Failures carrying equal values agree. Equality is the value type's own
        ///     (<see cref="EqualityComparer{T}.Default" />), so a type without value equality agrees
        ///     only with the same instance.
        /// </remarks>
        /// <typeparam name="T">The value type.</typeparam>
        /// <param name="exceptionMessage">The message of the exception thrown on ambiguity.</param>
        /// <returns>The aggregator.</returns>
        public static Func<IEnumerable<T>, T?> SingleOrDefault<T>(string exceptionMessage)
            => SingleOrThrow<T>(exceptionMessage.GuardNotNull());
    }

    private static Func<IEnumerable<T>, T?> SingleOrThrow<T>(string exceptionMessage)
        => values =>
        {
            var materialized = values
                .Distinct()
                .ToList();
            return materialized.Count <= 1
                ? materialized.FirstOrDefault()
                : throw new InvalidOperationException(exceptionMessage);
        };
}
