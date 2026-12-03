namespace BlissfulResults;

/// <summary>
///     The outcome of an operation that has no value to return: success, or one or more
///     <see cref="Failure" />s.
/// </summary>
/// <remarks>
///     Results compare by value: two results are equal when they carry equal failures in the same
///     order, so a test can assert against an expected result.
/// </remarks>
public sealed class Result : ResultBase, IEquatable<Result>
{
    private static readonly Result Success = new([]);

    private Result(Failure[] failures)
        : base(failures) { }

    /// <summary>
    ///     A successful result.
    /// </summary>
    /// <returns>The result.</returns>
    public static Result Ok()
        => Success;

    /// <summary>
    ///     A successful result carrying a value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static Result<T> Ok<T>(T value)
        => Result<T>.Ok(value);

    /// <summary>
    ///     A failed result.
    /// </summary>
    /// <param name="failure">The failure.</param>
    /// <returns>The result.</returns>
    public static Result Fail(Failure failure)
        => new([failure.GuardNotNull()]);

    /// <summary>
    ///     A failed result carrying several failures.
    /// </summary>
    /// <param name="failures">The failures. Must not be empty.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="failures" /> is empty or contains <c>null</c>.</exception>
    public static Result Fail(IEnumerable<Failure> failures)
        => new(Materialize(failures));

    /// <summary>
    ///     A failed result of the given value type.
    /// </summary>
    /// <typeparam name="T">The value type the result would have carried.</typeparam>
    /// <param name="failure">The failure.</param>
    /// <returns>The result.</returns>
    public static Result<T> Fail<T>(Failure failure)
        => Result<T>.Fail([failure.GuardNotNull()]);

    /// <summary>
    ///     A failed result of the given value type, carrying several failures.
    /// </summary>
    /// <typeparam name="T">The value type the result would have carried.</typeparam>
    /// <param name="failures">The failures. Must not be empty.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="failures" /> is empty or contains <c>null</c>.</exception>
    public static Result<T> Fail<T>(IEnumerable<Failure> failures)
        => Result<T>.Fail(Materialize(failures));

    /// <summary>
    ///     Combines several results: successful when all of them are, and carrying every failure
    ///     otherwise.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>The combined result.</returns>
    public static Result Merge(params Result[] results)
        => Merge(results.AsEnumerable());

    /// <summary>
    ///     Combines several results: successful when all of them are, and carrying every failure
    ///     otherwise.
    /// </summary>
    /// <param name="results">The results to combine.</param>
    /// <returns>The combined result.</returns>
    public static Result Merge(IEnumerable<Result> results)
    {
        var failures = NoNullElements(results, nameof(results))
            .SelectMany(result => result.FailuresArray)
            .ToArray();
        return failures.Length == 0
            ? Ok()
            : new Result(failures);
    }

    /// <summary>
    ///     Combines several results into one carrying all their values, or every failure.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="results">The results to combine.</param>
    /// <returns>The combined result.</returns>
    public static Result<IReadOnlyList<T>> Merge<T>(params Result<T>[] results)
        => Merge(results.AsEnumerable());

    /// <summary>
    ///     Combines several results into one carrying all their values, or every failure.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="results">The results to combine.</param>
    /// <returns>The combined result.</returns>
    public static Result<IReadOnlyList<T>> Merge<T>(IEnumerable<Result<T>> results)
    {
        var materialized = NoNullElements(results, nameof(results));
        var failures = materialized
            .SelectMany(result => result.FailuresArray)
            .ToArray();

        return failures.Length == 0
            ? Ok<IReadOnlyList<T>>(
                materialized
                    .Select(result => result.Value)
                    .ToArray())
            : Result<IReadOnlyList<T>>.Fail(failures);
    }

    /// <summary>
    ///     Whether this result says the same thing as another one.
    /// </summary>
    /// <param name="other">The result to compare with.</param>
    /// <returns><c>true</c> when both carry equal failures in the same order.</returns>
    public bool Equals(Result? other)
        => other is not null && FailuresEqual(other);

    /// <inheritdoc />
    public override bool Equals(object? obj)
        => obj is Result other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
        => FailuresHashCode();

    internal Result<T> Reshape<T>()
        => IsFailure
            ? Result<T>.Fail(FailuresArray)
            : throw new InvalidOperationException(
                $"A successful Result cannot be re-shaped to Result<{typeof(T).Name}>. " +
                "Use Produce to supply a value.");

    /// <summary>
    ///     Turns a failure into a failed result.
    /// </summary>
    /// <param name="failure">The failure.</param>
    public static implicit operator Result(Failure failure)
        => Fail(failure);

    internal static Failure[] Materialize(IEnumerable<Failure> failures)
    {
        var materialized = NoNullElements(failures, nameof(failures));
        return materialized.Length > 0
            ? materialized
            : throw new ArgumentException("A failed result must carry at least one failure.", nameof(failures));
    }

    private static TElement[] NoNullElements<TElement>(IEnumerable<TElement> elements, string parameterName)
        where TElement : class
    {
        var materialized = elements
            .GuardNotNull(receiverName: parameterName)
            .ToArray();
        return materialized.Contains(null)
            ? throw new ArgumentException("The sequence must not contain null.", parameterName)
            : materialized;
    }
}
