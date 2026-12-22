namespace BlissfulResults;

/// <summary>
///     The outcome of an operation that returns a value: the value, or one or more
///     <see cref="Failure" />s — never both, and never neither.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <remarks>
///     There is no way to peek at the value of a failed result. Either the result succeeded and the
///     value is there, or it failed and there is nothing to look at. Reading the value directly, which
///     throws on the failure track, is opt-in through <c>BlissfulResults.CanThrow</c>.
///     <para>
///         <c>Result&lt;Failure&gt;</c>, a result whose value is itself a failure, is legal but
///         ambiguous: a <see cref="Failure" /> could be meant as the value or as the reason the
///         result failed. The implicit conversions therefore do not compile for it (CS0457); say
///         which one is meant with <see cref="Result.Ok{T}(T)" /> or
///         <see cref="Result.Fail{T}(Failure, ReadOnlySpan{Failure})" />.
///     </para>
///     <para>
///         Results compare by value: two successes are equal when their values are (by
///         <see cref="EqualityComparer{T}.Default" />), two failures when they carry equal failures in
///         the same order.
///     </para>
/// </remarks>
public sealed class Result<T> : ResultBase, IEquatable<Result<T>>, IFailable<Result<T>>
{
    private readonly T _value;

    private Result(T value, Failure[] failures)
        : base(failures)
        => _value = value;

    internal T Value
        => IsSuccess
            ? _value
            : throw new InvalidOperationException(
                $"A failed Result<{typeof(T).Name}> has no value. Failures:{Environment.NewLine}" +
                string.Join(Environment.NewLine, Failures.Select(failure => failure.ToString())));

    /// <summary>
    ///     Drops the value, keeping only success or failure.
    /// </summary>
    /// <returns>The non-generic result.</returns>
    public Result DropValue()
        => IsSuccess
            ? Result.Ok()
            : Result.FromFailures(FailuresArray);

    /// <summary>
    ///     Whether this result says the same thing as another one.
    /// </summary>
    /// <param name="other">The result to compare with.</param>
    /// <returns><c>true</c> when both carry equal values, or equal failures in the same order.</returns>
    public bool Equals(Result<T>? other)
        => other is not null
            && FailuresEqual(other)
            && (IsFailure || EqualityComparer<T>.Default.Equals(_value, other._value));

    /// <inheritdoc />
    public override bool Equals(object? obj)
        => obj is Result<T> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
        => IsSuccess
            ? HashCode.Combine(_value)
            : FailuresHashCode();

    internal Result<TNew> Reshape<TNew>()
        => IsFailure
            ? Result<TNew>.Fail(FailuresArray)
            : throw new InvalidOperationException(
                $"A successful Result<{typeof(T).Name}> cannot be re-shaped to " +
                $"Result<{typeof(TNew).Name}>. Use Map to convert the value.");

    /// <summary>
    ///     Turns a value into a successful result.
    /// </summary>
    /// <param name="value">The value.</param>
    public static implicit operator Result<T>(T value)
        => Ok(value);

    /// <summary>
    ///     Turns a failure into a failed result.
    /// </summary>
    /// <param name="failure">The failure.</param>
    public static implicit operator Result<T>(Failure failure)
        => Fail([failure.GuardNotNull()]);

    static Result<T> IFailable<Result<T>>.FromFailure(Failure failure)
        => Result.Fail<T>(failure);

    internal static Result<T> Ok(T value)
        => new(value, []);

    internal static Result<T> Fail(Failure[] failures)
        => new(default!, failures);
}
