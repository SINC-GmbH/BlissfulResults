namespace BlissfulResults;

/// <summary>
///     Ready-made aggregators for <see cref="IFailureProperty{TSelf,TValue}.Aggregator" />.
/// </summary>
/// <remarks>
///     <c>SingleOrDefault</c>, which throws when several failures disagree, is opt-in through
///     <c>BlissfulResults.CanThrow</c>.
/// </remarks>
public static class Aggregators
{
    /// <summary>
    ///     Takes the first value, ignoring any others, or <c>default</c> when there is none.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The aggregator.</returns>
    public static Func<IEnumerable<T>, T?> FirstOrDefault<T>()
        => values => values.FirstOrDefault();

    /// <summary>
    ///     Takes the largest value, or <c>default</c> when there is none.
    /// </summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>The aggregator.</returns>
    public static Func<IEnumerable<T>, T> MaxOrDefault<T>()
        where T : struct, IComparable<T>
        => values =>
        {
            var materialized = values.ToList();
            return materialized.Count == 0
                ? default
                : materialized.Max();
        };

    /// <summary>
    ///     Concatenates the values of every failure into one collection.
    /// </summary>
    /// <typeparam name="T">The element type of the collections.</typeparam>
    /// <returns>The aggregator.</returns>
    public static Func<IEnumerable<IReadOnlyCollection<T>>, IReadOnlyCollection<T>?> Concat<T>()
        => collections => collections
            .SelectMany(collection => collection)
            .ToList();
}
