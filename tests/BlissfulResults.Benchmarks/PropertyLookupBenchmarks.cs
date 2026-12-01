using BenchmarkDotNet.Attributes;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     Finding a typed slot among a failure's properties: by a string key declared on the property
///     type (how slots used to be stored) against by the property type itself (how they are stored
///     now), plus the library's own read for reference. Three slots, the one read is the last.
/// </summary>
[MemoryDiagnoser]
public class PropertyLookupBenchmarks
{
    private readonly Dictionary<string, object> _byKey = new()
    {
        [OrderIdProperty.Key] = new OrderIdProperty("order-7"),
        [AttemptsProperty.Key] = new AttemptsProperty(3),
        [RemarkProperty.Key] = new RemarkProperty("late"),
    };

    private readonly Dictionary<Type, object> _byType = new()
    {
        [typeof(OrderIdProperty)] = new OrderIdProperty("order-7"),
        [typeof(AttemptsProperty)] = new AttemptsProperty(3),
        [typeof(RemarkProperty)] = new RemarkProperty("late"),
    };

    private readonly Dictionary<Type, object> _byTypeIdentity = new(ReferenceEqualityComparer.Instance)
    {
        [typeof(OrderIdProperty)] = new OrderIdProperty("order-7"),
        [typeof(AttemptsProperty)] = new AttemptsProperty(3),
        [typeof(RemarkProperty)] = new RemarkProperty("late"),
    };

    private readonly KeyValuePair<Type, object>[] _scanned =
    [
        new(typeof(OrderIdProperty), new OrderIdProperty("order-7")),
        new(typeof(AttemptsProperty), new AttemptsProperty(3)),
        new(typeof(RemarkProperty), new RemarkProperty("late")),
    ];

    private readonly Failure _failure = FailureBuilder
        .For(new ErrorCode("ERR-1"), "Title")
        .WithProperty<OrderIdProperty, string>(new OrderIdProperty("order-7"))
        .WithProperty<AttemptsProperty, int>(new AttemptsProperty(3))
        .WithProperty<RemarkProperty, string>(new RemarkProperty("late"))
        .BuildFailure();

    private interface IKeyed<TSelf>
        where TSelf : IKeyed<TSelf>
    {
        static abstract string Key { get; }
    }

    [Benchmark(Baseline = true)]
    public object? By_string_key()
        => FindByKey<RemarkProperty>();

    [Benchmark]
    public object? By_type()
        => FindByType<RemarkProperty>();

    [Benchmark]
    public object? By_type_identity()
        => FindByTypeIdentity<RemarkProperty>();

    [Benchmark]
    public object? By_type_scan()
        => FindByScan<RemarkProperty>();

    [Benchmark]
    public string? Failure_GetProperty()
        => _failure.GetProperty<RemarkProperty, string>();

    // Generic, like the library's reads, so the key comes from a static member of the type argument.
    private object? FindByKey<TProperty>()
        where TProperty : IKeyed<TProperty>
        => _byKey.TryGetValue(TProperty.Key, out var slot) ? slot : null;

    private object? FindByType<TProperty>()
        => _byType.TryGetValue(typeof(TProperty), out var slot) ? slot : null;

    private object? FindByTypeIdentity<TProperty>()
        => _byTypeIdentity.TryGetValue(typeof(TProperty), out var slot) ? slot : null;

    private object? FindByScan<TProperty>()
    {
        foreach (var (type, slot) in _scanned)
        {
            if (type == typeof(TProperty))
            {
                return slot;
            }
        }

        return null;
    }

    private sealed record OrderIdProperty(string Value)
        : IFailureProperty<OrderIdProperty, string>, IKeyed<OrderIdProperty>
    {
        public static string Key => "OrderId";

        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }

    private sealed record AttemptsProperty(int Value)
        : IFailureProperty<AttemptsProperty, int>, IKeyed<AttemptsProperty>
    {
        public static string Key => "Attempts";

        public static Func<IEnumerable<int>, int> Aggregator => Aggregators.MaxOrDefault<int>();
    }

    private sealed record RemarkProperty(string Value)
        : IFailureProperty<RemarkProperty, string>, IKeyed<RemarkProperty>
    {
        public static string Key => "Remark";

        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }
}
