using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Blissful = BlissfulResults;
using Fluent = FluentResults;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     Reading what a failure carries: the error code, a known property here and metadata in
///     FluentResults, and a custom value, a typed property here and metadata there. Each is read
///     from the failure itself and through a result holding that one failure.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class FailureDataBenchmarks
{
    private const string OrderId = "order-7";
    private const string ErrorCodeKey = "ErrorCode";
    private const string OrderIdKey = "OrderId";

    private readonly Fluent.Error _error;
    private readonly Fluent.Result<int> _fluentResult;
    private readonly Blissful.Failure _failure;
    private readonly Blissful.Result<int> _blissfulResult;

    public FailureDataBenchmarks()
    {
        _error = Samples.FluentError().WithMetadata(OrderIdKey, OrderId);
        _fluentResult = Fluent.Result.Fail<int>(_error);
        _failure = FailureBuilder
            .For(Samples.BlissfulErrorCode, Samples.Title)
            .WithProperty<OrderIdProperty, string>(new OrderIdProperty(OrderId))
            .Build();
        _blissfulResult = Blissful.Result.Fail<int>(_failure);
    }

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Read error code")]
    public string? Fluent_Read_error_code()
        => ReadMetadata(_error, ErrorCodeKey);

    [Benchmark]
    [BenchmarkCategory("Read error code")]
    public Blissful.ErrorCode Blissful_Read_error_code()
        => _failure.ErrorCode;

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Read custom property")]
    public string? Fluent_Read_custom_property()
        => ReadMetadata(_error, OrderIdKey);

    [Benchmark]
    [BenchmarkCategory("Read custom property")]
    public string? Blissful_Read_custom_property()
        => _failure.GetProperty<OrderIdProperty, string>();

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Check result for error code")]
    public bool Fluent_Check_error_code()
        => _fluentResult.HasError(static error => ReadMetadata(error, ErrorCodeKey) == Samples.ErrorCode);

    [Benchmark]
    [BenchmarkCategory("Check result for error code")]
    public bool Blissful_Check_error_code()
        => _blissfulResult.HasErrorCode(Samples.BlissfulErrorCode);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Read custom property from result")]
    public string? Fluent_Read_custom_property_from_result()
        => _fluentResult.Errors
            .Select(static error => ReadMetadata(error, OrderIdKey))
            .FirstOrDefault(static value => value is not null);

    [Benchmark]
    [BenchmarkCategory("Read custom property from result")]
    public string? Blissful_Read_custom_property_from_result()
        => _blissfulResult.GetProperty<OrderIdProperty, string>();

    private static string? ReadMetadata(Fluent.IError error, string key)
        => error.Metadata.TryGetValue(key, out var value) ? value as string : null;

    private sealed record OrderIdProperty(string Value) : IFailureProperty<OrderIdProperty, string>
    {
        public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
    }
}
