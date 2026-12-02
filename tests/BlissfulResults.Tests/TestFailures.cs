namespace BlissfulResults.Tests;

/// <summary>
///     The failures the tests fail with. Deliberately built through the real builder — there is no
///     back door for constructing a <see cref="Failure" />, and no way to express the old
///     "successful result carrying an error reason" smell.
/// </summary>
internal static class TestFailures
{
    internal static readonly ErrorCode BrokeCode = new("TEST-1");
    internal static readonly ErrorCode SideEffectCode = new("TEST-2");
    internal static readonly ErrorCode OtherCode = new("TEST-3");

    internal static Failure SomethingBroke(string detail = "something broke")
        => FailureBuilder
            .For(BrokeCode, "Something broke")
            .WithDetails(detail)
            .BuildFailure();

    internal static Failure SideEffectBroke(string detail = "the side effect broke")
        => FailureBuilder
            .For(SideEffectCode, "Side effect broke")
            .WithDetails(detail)
            .BuildFailure();

    internal static Failure SomethingElseBroke(string detail = "something else broke")
        => FailureBuilder
            .For(OtherCode, "Something else broke")
            .WithDetails(detail)
            .BuildFailure();
}

/// <summary>
///     The results the tests start from.
/// </summary>
internal static class MockResults
{
    internal const string Value = "some string";

    internal static Result ThatWorked()
        => Result.Ok();

    internal static Result SomethingBroke()
        => Result.Fail(TestFailures.SomethingBroke());

    internal static Result<string> GenericThatWorked()
        => Result.Ok(Value);

    internal static Result<string> GenericSomethingBroke()
        => Result.Fail<string>(TestFailures.SomethingBroke());

    internal static Task<Result> AsyncThatWorked()
        => Task.FromResult(ThatWorked());

    internal static Task<Result> AsyncSomethingBroke()
        => Task.FromResult(SomethingBroke());

    internal static Task<Result<string>> AsyncGenericThatWorked()
        => Task.FromResult(GenericThatWorked());

    internal static Task<Result<string>> AsyncGenericSomethingBroke()
        => Task.FromResult(GenericSomethingBroke());
}

/// <summary>
///     Side effects and branches the tests hand to the combinators, recording whether they ran.
/// </summary>
internal sealed class SideEffectSpy
{
    public int Invocations { get; private set; }

    public bool WasInvoked => Invocations > 0;

    public string? LastValue { get; private set; }

    public Result Succeed(string value)
    {
        Record(value);
        return Result.Ok();
    }

    public Result Fail(string value)
    {
        Record(value);
        return Result.Fail(TestFailures.SideEffectBroke());
    }

    public Task<Result> SucceedAsync(string value)
        => Task.FromResult(Succeed(value));

    public Task<Result> FailAsync(string value)
        => Task.FromResult(Fail(value));

    public void Run(string value)
        => Record(value);

    public void Run()
        => Record(null);

    public Task RunAsync(string value)
    {
        Record(value);
        return Task.CompletedTask;
    }

    public Task RunAsync()
    {
        Record(null);
        return Task.CompletedTask;
    }

    private void Record(string? value)
    {
        Invocations++;
        LastValue = value;
    }
}
