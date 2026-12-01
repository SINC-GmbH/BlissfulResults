using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;
using Blissful = BlissfulResults;
using Fluent = FluentResults;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     Map on both tracks. The input results are created once, so only the map itself is measured.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class MapBenchmarks
{
    private readonly Fluent.Result<int> _fluentSuccess = Fluent.Result.Ok(Samples.Value);
    private readonly Fluent.Result<int> _fluentFailure = Fluent.Result.Fail<int>(Samples.FluentError());
    private readonly Blissful.Result<int> _blissfulSuccess = Blissful.Result.Ok(Samples.Value);
    private readonly Blissful.Result<int> _blissfulFailure = Blissful.Result.Fail<int>(Samples.BlissfulFailure());

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Map success")]
    public Fluent.Result<long> Fluent_Map_success()
        => _fluentSuccess.Map(static value => (long)value * 2);

    [Benchmark]
    [BenchmarkCategory("Map success")]
    public Blissful.Result<long> Blissful_Map_success()
        => _blissfulSuccess.Map(static value => (long)value * 2);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Map failure")]
    public Fluent.Result<long> Fluent_Map_failure()
        => _fluentFailure.Map(static value => (long)value * 2);

    [Benchmark]
    [BenchmarkCategory("Map failure")]
    public Blissful.Result<long> Blissful_Map_failure()
        => _blissfulFailure.Map(static value => (long)value * 2);
}
