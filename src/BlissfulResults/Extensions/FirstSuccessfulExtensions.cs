using System.Runtime.CompilerServices;

namespace BlissfulResults.Extensions;

/// <summary>
///     Extension methods that evaluate a sequence of attempts in order and return the first success.
/// </summary>
/// <remarks>
///     Each link may carry a continuation condition: a predicate on its failed result deciding
///     whether to try the next link or give up early. When no link succeeds, every failure collected
///     along the way is returned.
///     <example>
///         <code>
/// var result = await new[]
/// {
///     new LinkAsync&lt;Token&gt;(() =&gt; ReadFromCache(key)),
///     new LinkAsync&lt;Token&gt;(() =&gt; FetchFromIdp(key),
///         ContinuationCondition: failed =&gt; failed.GetSeverity() &lt; FailureSeverity.High),
/// }.FirstSuccessful();
///         </code>
///     </example>
/// </remarks>
public static class FirstSuccessfulExtensions
{
    /// <typeparam name="T">Generic type of the result.</typeparam>
    /// <param name="links">The links to evaluate.</param>
    extension<T>(IEnumerable<Link<T>> links)
    {
        /// <summary>
        ///     Evaluates the links in order and returns the first success, or every failure collected.
        /// </summary>
        /// <param name="filePath">Filled in by the compiler; the origin of the failure when there are no links.</param>
        /// <param name="lineNumber">Filled in by the compiler; the origin of the failure when there are no links.</param>
        /// <returns>The first successful result, or the collected failures.</returns>
        public Result<T> FirstSuccessful(
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
            => Evaluate(
                links.GuardNotNull(filePath),
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result<T>.Fail,
                CallSite(filePath, lineNumber));
    }

    extension(IEnumerable<Link> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}},string,int)" />
        public Result FirstSuccessful(
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
            => Evaluate(
                links.GuardNotNull(filePath),
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.FromFailures,
                CallSite(filePath, lineNumber));
    }

    extension<T>(IEnumerable<LinkAsync<T>> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}},string,int)" />
        public Task<Result<T>> FirstSuccessful(
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
            => EvaluateAsync(
                links.GuardNotNull(filePath),
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result<T>.Fail,
                CallSite(filePath, lineNumber));
    }

    extension(IEnumerable<LinkAsync> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}},string,int)" />
        public Task<Result> FirstSuccessful(
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
            => EvaluateAsync(
                links.GuardNotNull(filePath),
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.FromFailures,
                CallSite(filePath, lineNumber));
    }

    private static FailureOrigin CallSite(string filePath, int lineNumber)
        => FailureOrigin.Capture(null, filePath, lineNumber);

    private static TResult Evaluate<TLink, TResult>(
        IEnumerable<TLink> links,
        Func<TLink, TResult> attempt,
        Func<TLink, Func<TResult, bool>?> continuationCondition,
        Func<Failure[], TResult> fail,
        FailureOrigin callSite)
        where TResult : ResultBase
    {
        var collected = new List<Failure>();

        foreach (var link in links)
        {
            var result = attempt(link);
            if (result.IsSuccess)
            {
                return result;
            }

            collected.AddRange(result.Failures);

            if (continuationCondition(link) is { } condition && !condition(result))
            {
                break;
            }
        }

        return fail(
            collected.Count > 0
                ? collected.ToArray()
                : [ResultFailures.NoLinksProvided(callSite)]);
    }

    private static async Task<TResult> EvaluateAsync<TLink, TResult>(
        IEnumerable<TLink> links,
        Func<TLink, Task<TResult>> attempt,
        Func<TLink, Func<TResult, bool>?> continuationCondition,
        Func<Failure[], TResult> fail,
        FailureOrigin callSite)
        where TResult : ResultBase
    {
        var collected = new List<Failure>();

        foreach (var link in links)
        {
            var result = await attempt(link).ConfigureAwait(false);
            if (result.IsSuccess)
            {
                return result;
            }

            collected.AddRange(result.Failures);

            if (continuationCondition(link) is { } condition && !condition(result))
            {
                break;
            }
        }

        return fail(
            collected.Count > 0
                ? collected.ToArray()
                : [ResultFailures.NoLinksProvided(callSite)]);
    }
}
