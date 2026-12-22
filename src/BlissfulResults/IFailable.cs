namespace BlissfulResults;

/// <summary>
///     A result type that can be created from a <see cref="Failure" />, for generic code that only
///     knows the result as a type parameter.
/// </summary>
/// <typeparam name="TSelf">The implementing result type itself.</typeparam>
/// <remarks>
///     <para>
///         Both <see cref="Result" /> and <see cref="Result{T}" /> implement it. Where the result type
///         is known, use <see cref="Result.Fail(Failure, ReadOnlySpan{Failure})" />,
///         <see cref="Result.Fail{T}(Failure, ReadOnlySpan{Failure})" /> or the implicit conversion instead.
///     </para>
///     <para>
///         A typical use is a pipeline behaviour that ends a request early, whatever result it answers with:
///         <code>
/// public static TResponse Reject&lt;TResponse&gt;(Failure failure)
///     where TResponse : ResultBase, IFailable&lt;TResponse&gt;
///     =&gt; TResponse.FromFailure(failure);
///         </code>
///     </para>
/// </remarks>
public interface IFailable<TSelf>
    where TSelf : IFailable<TSelf>
{
    /// <summary>
    ///     Creates a failed result carrying the failure.
    /// </summary>
    /// <param name="failure">The failure.</param>
    /// <returns>The failed result.</returns>
    static abstract TSelf FromFailure(Failure failure);
}
