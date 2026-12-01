using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BlissfulResults.CanThrow;
using Blissful = BlissfulResults;
using Fluent = FluentResults;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     Creating results: a success, a failure wrapped around an existing failure, and a failure built
///     from scratch. The last one includes capturing the failure's origin.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class CreationBenchmarks
{
    private readonly Blissful.Failure _failure = Samples.BlissfulFailure();
    private readonly Fluent.Error _error = Samples.FluentError();

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Ok")]
    public Fluent.Result<int> Fluent_Ok()
        => Fluent.Result.Ok(Samples.Value);

    [Benchmark]
    [BenchmarkCategory("Ok")]
    public Blissful.Result<int> Blissful_Ok()
        => Blissful.Result.Ok(Samples.Value);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Fail with existing failure")]
    public Fluent.Result<int> Fluent_Fail_existing()
        => Fluent.Result.Fail<int>(_error);

    [Benchmark]
    [BenchmarkCategory("Fail with existing failure")]
    public Blissful.Result<int> Blissful_Fail_existing()
        => Blissful.Result.Fail<int>(_failure);

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Fail with new failure")]
    public Fluent.Result<int> Fluent_Fail_new()
        => Fluent.Result.Fail<int>(new Fluent.Error(Samples.Title).WithMetadata("ErrorCode", Samples.ErrorCode));

    [Benchmark]
    [BenchmarkCategory("Fail with new failure")]
    public Blissful.Result<int> Blissful_Fail_new()
        => FailureBuilder
            .For(Samples.BlissfulErrorCode, Samples.Title)
            .BuildResult<int>();
}
