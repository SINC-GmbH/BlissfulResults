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
        /// <returns>The first successful result, or the collected failures.</returns>
        public Result<T> FirstSuccessful()
            => Evaluate(
                links,
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.Fail<T>);
    }

    extension(IEnumerable<Link> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}})" />
        public Result FirstSuccessful()
            => Evaluate(
                links,
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.Fail);
    }

    extension<T>(IEnumerable<LinkAsync<T>> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}})" />
        public Task<Result<T>> FirstSuccessful()
            => EvaluateAsync(
                links,
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.Fail<T>);
    }

    extension(IEnumerable<LinkAsync> links)
    {
        /// <inheritdoc cref="FirstSuccessful{T}(IEnumerable{Link{T}})" />
        public Task<Result> FirstSuccessful()
            => EvaluateAsync(
                links,
                link => link.Attempt(),
                link => link.ContinuationCondition,
                Result.Fail);
    }

    private static TResult Evaluate<TLink, TResult>(
        IEnumerable<TLink> links,
        Func<TLink, TResult> attempt,
        Func<TLink, Func<TResult, bool>?> continuationCondition,
        Func<IEnumerable<Failure>, TResult> fail)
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

        return fail(collected.Count > 0 ? collected : [ResultFailures.NoLinksProvided()]);
    }

    private static async Task<TResult> EvaluateAsync<TLink, TResult>(
        IEnumerable<TLink> links,
        Func<TLink, Task<TResult>> attempt,
        Func<TLink, Func<TResult, bool>?> continuationCondition,
        Func<IEnumerable<Failure>, TResult> fail)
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

        return fail(collected.Count > 0 ? collected : [ResultFailures.NoLinksProvided()]);
    }
}
