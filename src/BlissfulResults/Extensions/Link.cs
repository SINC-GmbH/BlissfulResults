namespace BlissfulResults.Extensions;

/// <summary>
///     One attempt in a <c>FirstSuccessful</c> chain.
/// </summary>
/// <typeparam name="T">Generic type of the result.</typeparam>
/// <param name="Attempt">The attempt to evaluate.</param>
/// <param name="ContinuationCondition">
///     Decides, given the failed result of this attempt, whether the chain should carry on with the
///     next link. <c>null</c> means always carry on.
/// </param>
public record Link<T>(
    Func<Result<T>> Attempt,
    Func<Result<T>, bool>? ContinuationCondition = null);

/// <summary>
///     One attempt in a <c>FirstSuccessful</c> chain.
/// </summary>
/// <param name="Attempt">The attempt to evaluate.</param>
/// <param name="ContinuationCondition">
///     Decides, given the failed result of this attempt, whether the chain should carry on with the
///     next link. <c>null</c> means always carry on.
/// </param>
public record Link(
    Func<Result> Attempt,
    Func<Result, bool>? ContinuationCondition = null);

/// <summary>
///     One asynchronous attempt in a <c>FirstSuccessful</c> chain.
/// </summary>
/// <typeparam name="T">Generic type of the result.</typeparam>
/// <param name="Attempt">The attempt to evaluate.</param>
/// <param name="ContinuationCondition">
///     Decides, given the failed result of this attempt, whether the chain should carry on with the
///     next link. <c>null</c> means always carry on.
/// </param>
public record LinkAsync<T>(
    Func<Task<Result<T>>> Attempt,
    Func<Result<T>, bool>? ContinuationCondition = null);

/// <summary>
///     One asynchronous attempt in a <c>FirstSuccessful</c> chain.
/// </summary>
/// <param name="Attempt">The attempt to evaluate.</param>
/// <param name="ContinuationCondition">
///     Decides, given the failed result of this attempt, whether the chain should carry on with the
///     next link. <c>null</c> means always carry on.
/// </param>
public record LinkAsync(
    Func<Task<Result>> Attempt,
    Func<Result, bool>? ContinuationCondition = null);
