namespace BlissfulResults;

/// <summary>
///     What <see cref="Result" /> and <see cref="Result{T}" /> have in common: the track a result is
///     on, and the failures it carries when that track is red.
/// </summary>
/// <remarks>
///     A result is on exactly one of two tracks. On the success track it carries no failures; on the
///     failure track it carries at least one. There is no third state, and no way to be on the
///     success track and hold a failure anyway.
/// </remarks>
public abstract class ResultBase
{
    private readonly Failure[] _failures;

    internal ResultBase(Failure[] failures)
        => _failures = failures;

    /// <summary>
    ///     Whether the operation succeeded.
    /// </summary>
    public bool IsSuccess => _failures.Length == 0;

    /// <summary>
    ///     Whether the operation failed.
    /// </summary>
    public bool IsFailure => _failures.Length > 0;

    /// <summary>
    ///     The failures. Empty on the success track, and never empty on the failure track.
    /// </summary>
    /// <remarks>
    ///     A read-only view, not the underlying array: results share their failures with the
    ///     results derived from them, so a cast back to an array must not be able to change them.
    /// </remarks>
    public IReadOnlyList<Failure> Failures
        => field ??= Array.AsReadOnly(_failures);

    /// <summary>
    ///     Whether any failure carries the given error code.
    /// </summary>
    /// <param name="errorCode">The code to look for.</param>
    /// <returns><c>true</c> when a failure carries it.</returns>
    public bool HasErrorCode(ErrorCode errorCode)
        => _failures.Any(HasCode(errorCode.GuardNotNull()));

    /// <summary>
    ///     Whether any failure satisfies the predicate.
    /// </summary>
    /// <param name="predicate">The predicate.</param>
    /// <returns><c>true</c> when a failure satisfies it.</returns>
    public bool HasFailure(Func<Failure, bool> predicate)
        => _failures.Any(predicate.GuardNotNull());

    /// <summary>
    ///     The first failure carrying the given error code, if any.
    /// </summary>
    /// <param name="errorCode">The code to look for.</param>
    /// <returns>The failure, or <c>null</c>.</returns>
    public Failure? FindFailure(ErrorCode errorCode)
        => _failures.FirstOrDefault(HasCode(errorCode.GuardNotNull()));

    /// <summary>
    ///     The error code of the result as a whole.
    /// </summary>
    /// <returns>
    ///     The single code the failures agree on, <see cref="ErrorCode.Multiple" /> when they do not,
    ///     and <see cref="ErrorCode.None" /> on the success track.
    /// </returns>
    public ErrorCode GetErrorCode()
    {
        var codes = _failures
            .Select(failure => failure.ErrorCode)
            .Distinct()
            .ToArray();
        return codes.Length switch
        {
            0 => ErrorCode.None,
            1 => codes[0],
            _ => ErrorCode.Multiple
        };
    }

    /// <summary>
    ///     The title of the result as a whole.
    /// </summary>
    /// <returns>
    ///     The single title the failures agree on, <c>"Multiple failures"</c> when they do not, and
    ///     <c>null</c> on the success track.
    /// </returns>
    public string? GetTitle()
    {
        var titles = _failures
            .Select(failure => failure.Title)
            .Distinct()
            .ToArray();
        return titles.Length switch
        {
            0 => null,
            1 => titles[0],
            _ => "Multiple failures"
        };
    }

    /// <summary>
    ///     The trace id of the result as a whole.
    /// </summary>
    /// <returns>
    ///     The single trace id the failures that carry one agree on, or <c>null</c> when they disagree,
    ///     when none carries one, and on the success track.
    /// </returns>
    public string? GetTraceId()
    {
        var traceIds = _failures
            .Select(failure => failure.TraceId)
            .OfType<string>()
            .Where(traceId => traceId.Length > 0)
            .Distinct()
            .ToArray();

        return traceIds.Length == 1
            ? traceIds[0]
            : null;
    }

    /// <summary>
    ///     The details of the result as a whole.
    /// </summary>
    /// <returns>
    ///     The details when only one is present, a bulleted list when there are several, and
    ///     <c>null</c> when no failure has any, including on the success track.
    /// </returns>
    public string? GetDetails()
    {
        var details = _failures
            .Select(failure => failure.Details)
            .OfType<string>()
            .Where(detail => detail.Length > 0)
            .Distinct()
            .ToArray();

        return details.Length switch
        {
            0 => null,
            1 => details[0],
            _ => string.Join(
                Environment.NewLine,
                details
                    .Select(detail => $"   - {detail}")
                    .Prepend("There were multiple failures with the following details:"))
        };
    }

    /// <summary>
    ///     The severity of the result as a whole: the worst of its failures.
    /// </summary>
    /// <returns>
    ///     The highest severity present, or <see cref="FailureSeverity.Unspecified" /> on the success
    ///     track.
    /// </returns>
    public FailureSeverity GetSeverity()
        => _failures.Length == 0
            ? FailureSeverity.Unspecified
            : _failures.Max(failure => failure.Severity);

    /// <summary>
    ///     The exception behind the result, if any.
    /// </summary>
    /// <returns>
    ///     The single exception carried by the failures, an <see cref="AggregateException" /> when
    ///     several carry one, or <c>null</c> when none does.
    /// </returns>
    public Exception? GetException()
    {
        var exceptions = _failures
            .Select(failure => failure.Exception)
            .OfType<Exception>()
            .ToArray();

        return exceptions.Length switch
        {
            0 => null,
            1 => exceptions[0],
            _ => new AggregateException("Several exceptions were carried by this result.", exceptions)
        };
    }

    /// <summary>
    ///     Reads a typed slot across all failures, collapsing them with the slot's aggregator.
    /// </summary>
    /// <typeparam name="TProperty">The property type identifying the slot.</typeparam>
    /// <typeparam name="TValue">The type of the value in the slot.</typeparam>
    /// <returns>The aggregated value, or <c>default</c> when no failure carries the slot.</returns>
    /// <remarks>
    ///     For a value type, <c>default</c> is indistinguishable from a carried value such as <c>0</c>;
    ///     use <see cref="HasProperty{TProperty,TValue}" /> to tell them apart.
    /// </remarks>
    public TValue? GetProperty<TProperty, TValue>()
        where TProperty : IFailureProperty<TProperty, TValue>
        => TProperty.Aggregator(
            _failures.SelectMany(failure => failure.EnumerateProperty<TProperty, TValue>()));

    /// <summary>
    ///     Whether any failure carries the given typed slot.
    /// </summary>
    /// <typeparam name="TProperty">The property type identifying the slot.</typeparam>
    /// <typeparam name="TValue">The type of the value in the slot.</typeparam>
    /// <returns><c>true</c> when at least one failure carries the slot.</returns>
    public bool HasProperty<TProperty, TValue>()
        where TProperty : IFailureProperty<TProperty, TValue>
        => _failures.Any(failure => failure.HasProperty<TProperty, TValue>());

    /// <inheritdoc />
    public override string ToString()
        => IsSuccess
            ? "Success"
            : $"Failure:{Environment.NewLine}{string.Join(Environment.NewLine, _failures.Select(f => f.ToString()))}";

    internal Failure[] FailuresArray => _failures;

    /// <summary>
    ///     Whether both results carry equal failures, in the same order.
    /// </summary>
    private protected bool FailuresEqual(ResultBase other)
        => _failures.AsSpan().SequenceEqual(other._failures);

    private protected int FailuresHashCode()
    {
        var hash = new HashCode();
        foreach (var failure in _failures)
        {
            hash.Add(failure);
        }

        return hash.ToHashCode();
    }

    private static Func<Failure, bool> HasCode(ErrorCode errorCode)
        => failure => failure.ErrorCode == errorCode;
}
