using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BlissfulResults;

/// <summary>
///     The only way to make a <see cref="Failure" />.
/// </summary>
/// <remarks>
///     <para>
///         An error code and a title are required, because a failure without them is one nobody can
///         act on. Everything else is optional and added by chaining.
///     </para>
///     <para>
///         Every <c>With…</c> method <b>sets</b> its property: calling one twice keeps the second
///         value. There is no silent first-write-wins.
///     </para>
///     <example>
///         <code>
/// return FailureBuilder
///     .For(OrderErrors.NotFound, "Order not found")
///     .WithDetails($"No order exists with id {orderId}.")
///     .WithSeverity(FailureSeverity.Low)
///     .BuildResult&lt;Order&gt;();
///         </code>
///     </example>
/// </remarks>
public sealed class FailureBuilder
{
    private readonly Dictionary<Type, FailurePropertySlot> _properties = [];
    private ErrorCode _errorCode;
    private string _title;
    private string _detail;
    private FailureSeverity _severity = FailureSeverity.Normal;
    private string? _traceId;
    private Exception? _exception;
    private FailureOrigin _origin;

    private FailureBuilder(ErrorCode errorCode, string title, string detail, FailureOrigin origin)
    {
        _errorCode = errorCode;
        _title = title;
        _detail = detail;
        _origin = origin;
        _traceId = Activity.Current?.Id;
    }

    /// <summary>
    ///     Starts building a failure.
    /// </summary>
    /// <param name="errorCode">The code identifying what went wrong.</param>
    /// <param name="title">A short, human-readable summary.</param>
    /// <param name="detail">The explanation behind the title.</param>
    /// <param name="filePath">Filled in by the compiler.</param>
    /// <param name="lineNumber">Filled in by the compiler.</param>
    /// <returns>The builder, for further chaining.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static FailureBuilder For(
        ErrorCode errorCode,
        string title,
        string detail = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new(
            errorCode.GuardNotNull(title, detail, filePath),
            title,
            detail,
            FailureOrigin.Capture(Assembly.GetCallingAssembly(), filePath, lineNumber));

    /// <summary>
    ///     Starts building a failure from an exception, taking its message as the title and
    ///     carrying the exception itself.
    /// </summary>
    /// <param name="errorCode">The code identifying what went wrong.</param>
    /// <param name="exception">The exception that caused the failure.</param>
    /// <param name="title">A summary. Defaults to the exception's message.</param>
    /// <param name="filePath">Filled in by the compiler.</param>
    /// <param name="lineNumber">Filled in by the compiler.</param>
    /// <returns>The builder, for further chaining.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static FailureBuilder ForException(
        ErrorCode errorCode,
        Exception exception,
        string? title = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new FailureBuilder(
                errorCode.GuardNotNull(exception, filePath),
                title ?? exception.Message,
                string.Empty,
                FailureOrigin.Capture(Assembly.GetCallingAssembly(), filePath, lineNumber))
            .WithException(exception);

    /// <summary>
    ///     Builds a failure in one call, for the common case that needs no further properties.
    /// </summary>
    /// <param name="errorCode">The code identifying what went wrong.</param>
    /// <param name="title">A short, human-readable summary.</param>
    /// <param name="detail">The explanation behind the title.</param>
    /// <param name="filePath">Filled in by the compiler.</param>
    /// <param name="lineNumber">Filled in by the compiler.</param>
    /// <returns>The failure.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Failure BuildFailure(
        ErrorCode errorCode,
        string title,
        string detail = "",
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new FailureBuilder(
                errorCode.GuardNotNull(title, detail, filePath),
                title,
                detail,
                FailureOrigin.Capture(Assembly.GetCallingAssembly(), filePath, lineNumber))
            .BuildFailure();

    /// <summary>
    ///     Sets the error code.
    /// </summary>
    /// <param name="errorCode">The code identifying what went wrong.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithErrorCode(ErrorCode errorCode)
    {
        _errorCode = errorCode.GuardNotNull();
        return this;
    }

    /// <summary>
    ///     Sets the title.
    /// </summary>
    /// <param name="title">A short, human-readable summary.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithTitle(string title)
    {
        _title = title.GuardNotNull();
        return this;
    }

    /// <summary>
    ///     Sets the detail.
    /// </summary>
    /// <param name="detail">The explanation behind the title.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithDetails(string detail)
    {
        _detail = detail.GuardNotNull();
        return this;
    }

    /// <summary>
    ///     Sets the severity. Defaults to <see cref="FailureSeverity.Normal" />.
    /// </summary>
    /// <param name="severity">How badly the failure is meant to be taken.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithSeverity(FailureSeverity severity)
    {
        _severity = severity;
        return this;
    }

    /// <summary>
    ///     Sets the trace id. Captured from <see cref="Activity.Current" /> by default.
    /// </summary>
    /// <param name="traceId">The id of the activity to attribute the failure to.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithTraceId(string? traceId)
    {
        _traceId = traceId;
        return this;
    }

    /// <summary>
    ///     Sets the origin. Captured from the caller of <see cref="For" /> by default.
    /// </summary>
    /// <param name="origin">Where the failure originated.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithOrigin(FailureOrigin origin)
    {
        _origin = origin;
        return this;
    }

    /// <summary>
    ///     Attaches the exception the failure came from.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithException(Exception exception)
    {
        _exception = exception.GuardNotNull();
        return this;
    }

    /// <summary>
    ///     Sets a typed slot. See <see cref="IFailureProperty{TSelf,TValue}" />.
    /// </summary>
    /// <typeparam name="TProperty">The property type identifying the slot.</typeparam>
    /// <typeparam name="TValue">The type of the value in the slot.</typeparam>
    /// <param name="property">The property carrying the value.</param>
    /// <returns>The builder, for further chaining.</returns>
    public FailureBuilder WithProperty<TProperty, TValue>(TProperty property)
        where TProperty : IFailureProperty<TProperty, TValue>
    {
        _properties[typeof(TProperty)] = new FailurePropertySlot(
            property.GuardNotNull(),
            TProperty.Label,
            property.Value?.ToString());
        return this;
    }

    /// <summary>
    ///     Builds the failure.
    /// </summary>
    /// <returns>The failure.</returns>
    public Failure BuildFailure()
        => new(
            _errorCode,
            _title,
            _detail,
            _severity,
            _traceId,
            _exception,
            _origin,
            _properties.Count > 0 ? new Dictionary<Type, FailurePropertySlot>(_properties) : null);

    /// <summary>
    ///     Builds the failure and wraps it in a failed result.
    /// </summary>
    /// <returns>The failed result.</returns>
    public Result BuildResult()
        => Result.Fail(BuildFailure());

    /// <summary>
    ///     Builds the failure and wraps it in a failed result of the given value type.
    /// </summary>
    /// <typeparam name="T">The value type the result would have carried.</typeparam>
    /// <returns>The failed result.</returns>
    public Result<T> BuildResult<T>()
        => Result.Fail<T>(BuildFailure());
}
