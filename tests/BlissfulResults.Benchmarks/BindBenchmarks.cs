using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BlissfulResults.CanThrow;
using BlissfulResults.Extensions;
using Blissful = BlissfulResults;
using Fluent = FluentResults;

namespace BlissfulResults.Benchmarks;

/// <summary>
///     Bind on both tracks, plus a short pipeline of three binds. The input results are created once;
///     on the success track the next step creates a new success, as a real step would.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class BindBenchmarks
{
    private readonly Fluent.Result<int> _fluentSuccess = Fluent.Result.Ok(Samples.Value);
    private readonly Fluent.Result<int> _fluentFailure = Fluent.Result.Fail<int>(Samples.FluentError());
    private readonly Blissful.Result<int> _blissfulSuccess = Blissful.Result.Ok(Samples.Value);
    private readonly Blissful.Result<int> _blissfulFailure = Blissful.Result.Fail<int>(Samples.BlissfulFailure());

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Bind success")]
    public Fluent.Result<long> Fluent_Bind_success()
        => _fluentSuccess.Bind(static value => Fluent.Result.Ok((long)value * 2));

    [Benchmark]
    [BenchmarkCategory("Bind success")]
    public Blissful.Result<long> Blissful_Bind_success()
        => _blissfulSuccess.Bind(static value => Blissful.Result.Ok((long)value * 2));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Bind failure")]
    public Fluent.Result<long> Fluent_Bind_failure()
        => _fluentFailure.Bind(static value => Fluent.Result.Ok((long)value * 2));

    [Benchmark]
    [BenchmarkCategory("Bind failure")]
    public Blissful.Result<long> Blissful_Bind_failure()
        => _blissfulFailure.Bind(static value => Blissful.Result.Ok((long)value * 2));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Three binds, success")]
    public Fluent.Result<string> Fluent_Pipeline_success()
        => _fluentSuccess
            .Bind(static value => Fluent.Result.Ok((long)value * 2))
            .Bind(static value => Fluent.Result.Ok(value + 1))
            .Bind(static value => Fluent.Result.Ok(value.ToString()));

    [Benchmark]
    [BenchmarkCategory("Three binds, success")]
    public Blissful.Result<string> Blissful_Pipeline_success()
        => _blissfulSuccess
            .Bind(static value => Blissful.Result.Ok((long)value * 2))
            .Bind(static value => Blissful.Result.Ok(value + 1))
            .Bind(static value => Blissful.Result.Ok(value.ToString()));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Three binds, failure")]
    public Fluent.Result<string> Fluent_Pipeline_failure()
        => _fluentFailure
            .Bind(static value => Fluent.Result.Ok((long)value * 2))
            .Bind(static value => Fluent.Result.Ok(value + 1))
            .Bind(static value => Fluent.Result.Ok(value.ToString()));

    [Benchmark]
    [BenchmarkCategory("Three binds, failure")]
    public Blissful.Result<string> Blissful_Pipeline_failure()
        => _blissfulFailure
            .Bind(static value => Blissful.Result.Ok((long)value * 2))
            .Bind(static value => Blissful.Result.Ok(value + 1))
            .Bind(static value => Blissful.Result.Ok(value.ToString()));
}
