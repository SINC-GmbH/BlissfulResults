# BlissfulResults

_Fluent railway-oriented error handling that focuses on the happy path._

`Result` types for .NET, with an opinionated, **strongly typed failure**.

- Targets `net10.0` (C# 14).
- **Zero dependencies.**

## Contents

- [Example](#example)
- [Railway-oriented result model](#railway-oriented-result-model)
- [Opinionated Failures](#opinionated-failures)
  - [The `Failure`](#the-failure)
  - [Extension of the Failure](#extension-of-the-failure)
  - [Reading across a result's failures](#reading-across-a-results-failures)
- [Creating and consuming a result](#creating-and-consuming-a-result)
- [The opt-in: `BlissfulResults.CanThrow`](#the-opt-in-blissfulresultscanthrow)
- [Extension reference](#extension-reference)
  - [Guarding & validation](#guarding--validation)
  - [Transforming & producing values](#transforming--producing-values)
  - [Branching & combining](#branching--combining)
  - [Side effects: `Do` vs. `Tap`](#side-effects-do-vs-tap)
  - [Side effects that cannot fail — `Do` family](#side-effects-that-cannot-fail--do-family)
  - [Side effects that may fail — `Tap` family](#side-effects-that-may-fail--tap-family)
  - [Leaving the rails](#leaving-the-rails)
  - [Failure handling](#failure-handling)
- [Comparison with FluentResults](#comparison-with-fluentresults)
- [Migrating from FluentResults](#migrating-from-fluentresults)
- [License](#license)

## Example

**Send the bill for a customer's open order:**
This is a simplified illustrative example of an algorithm and shows how it directly translates into a railway.

1. Get the customer, fail if there is none, or if the customer is blocked
2. Get the open order of the customer, fail if the order is empty.
3. Create the bill (external dependency, can fail).
4. Above the credit limit, request an approval. This can fail.
5. Send the bill (external dependency, can fail)
6. Log that it was sent successfully.
7. Return the bill number.
8. If any step failed, log why.

```csharp
async Task<Result<BillNumber>> SendBill(CustomerId id)
    => await _customers
        .Find(id)
        .EnsureNotNull(() => Failures.UnknownCustomer(id))
        .Ensure(customer => !customer.IsBlocked, Failures.Blocked)
        .Bind(customer => _orders.GetOpenOrder(customer.Id))
        .Ensure(order => order.Lines.Count > 0, Failures.EmptyOrder)
        .Bind(order => _billings.CreateBill(order))
        .TapIf(bill => bill.Total > CreditLimit, _approvals.Request)
        .Tap(_mailer.Send)
        .Do(bill => _log.Info($"Sent bill {bill.Number}"))
        .Map(bill => bill.Number)
        .IfFailed(_log.Warn);
```

The steps are almost verbatim translated to code, none of them checks explicitly for success or failure. When a step fails,
the remaining steps are skipped and its failure travels to the end (with the exception of IfFailed, which peeks at the failure).
Synchronous and asynchronous steps mix freely: `Find`, `GetOpenOrder`, `Request` and `Send` are asynchronous, the rest not.

## Railway-oriented result model

The library implements the [Railway Oriented Programming](https://fsharpforfunandprofit.com/rop/) approach to error handling.
A `Result` / `Result<T>` is on one of two tracks: **success** (carries a value) or **failure** (carries at least one `Failure`).

Every extension method follows the same contract:

- On a **failed** input, the operation is **skipped** and the failures are forwarded unchanged.
- On a **successful** input, the operation runs.

Because of this you rarely branch by hand. You describe the happy path and let failures
short-circuit.

In contrast to other result implementations, we have eliminated all exceptions from this library, as we strongly believe that a results library, which offers an
alternative approach to errors than exceptions, should _not itself produce exceptions_. Hence,
everything in `BlissfulResults` and `BlissfulResults.Extensions` is safe by design: no member throws because a
result is on the wrong track.

One notable exception to the rule: `ArgumentNullException`s thrown when consumers pass nulls into our api. If the consuming application does not enable _nullable reference types_ and/or passes nulls deliberately, there is nothing we can do.

However, in the namespace [`BlissfulResults.CanThrow`](#the-opt-in-blissfulresultscanthrow) there are some opt-in apis that, as the name says, can throw. We discourage using them as much as possible.

## Opinionated Failures

Failures are strongly typed to the `Failure` type (see below). This type comes with a set of properties that appeared useful in all our practical experience. There is no open metadata dictionary, no string keys, and nothing to mistype.

However, we also provide the possibility to enhance the `Failure` by domain/use-case specific type-safe data by implementing the generic `IFailureProperty` interface (more on that below).

The only way to create a failure is via a provided builder:

```csharp
public static readonly ErrorCode OrderNotFound = new("ORD-1042");

return FailureBuilder
    .For(OrderNotFound, "Order not found")
    .WithDetails($"No order exists with id {orderId}.")
    .WithSeverity(FailureSeverity.Low)
    .BuildResult<Order>();
```

### The `Failure`

These are the properties the `Failure` type carries:

```csharp
public sealed class Failure
{
    public ErrorCode ErrorCode        { get; }   // required
    public string  Title              { get; }   // required
    public string? Details            { get; }
    public FailureSeverity Severity   { get; }   // Unspecified | Low | Normal | High | Critical
    public string? TraceId            { get; }   // trace id of Activity.Current, automatically
    public Exception? Exception       { get; }
    public FailureOrigin Origin       { get; }   // assembly, file, line — automatically
}
```

`ErrorCode` is a small record wrapping the code's string.
`Failure` is immutable and compares by value, so a test can assert against an expected failure.
`Result` and `Result<T>` compare by value too: equal values, or equal failures in the same order.
`Origin` and `TraceId` are deliberately left out of equality: they record _where_ and _during
which request_ a failure was made, not _what_ went wrong.

### Extension of the Failure

In order to extend the `Failure` by an additional property, the first step is to define a type for that property which implements the `IFailureProperty`
interface. Part of the interface implementation is a generic `Value` property (e.g., `string` in the example below), as well as an aggregator
implementation (since a result can have multiple failures and in order to extract the property, the property has to provide an aggregation logic):

```csharp
// Example of a custom failure property
public sealed record SomeCustomProperty(string Value) : IFailureProperty<SomeCustomProperty, string>
{
    public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
}

// It can be set fluently by the generic `WithProperty` method on the builder
var failure = FailureBuilder.For(OrderNotFound, "Not found")
    .WithProperty<SomeCustomProperty, string>(new SomeCustomProperty(id))
    .BuildFailure();

// It can be extracted using `GetProperty` on the failure, or using the aggregator internally, on the result
var customProp = failure.GetProperty<SomeCustomProperty, string>();
var aggregatedCustomProp = result.GetProperty<SomeCustomProperty, string>();

// An absent property reads as `default`, which for a value type looks like a real value (e.g. 0).
// `HasProperty` tells them apart, on the failure or on the result (true if any failure carries it)
var isPresent = failure.HasProperty<SomeCustomProperty, string>();
var isPresentOnAny = result.HasProperty<SomeCustomProperty, string>();
```

Internally, the type identifies the data point - you cannot have two additional properties _of same type_.

The library already ships a few standard aggregators in the static class `Aggregators`, like `FirstOrDefault`, `MaxOrDefault` and `Concat` and
`SingleOrDefault` in the opt-in namespace. [`BlissfulResults.CanThrow`](#the-opt-in-blissfulresultscanthrow).

### Reading across a result's failures

A result may carry several failures, so the aggregating reads live on the result (as well as some other convenient methods):

```csharp
result.GetErrorCode();          // the single code, ErrorCode.Multiple, or ErrorCode.None
result.GetDetails();            // the details, a bulleted list of several, or null
result.GetSeverity();           // the worst severity present
result.GetException();          // the single exception, or an AggregateException
result.HasErrorCode(OrderNotFound);
result.FindFailure(OrderNotFound);
result.HasFailure(failure => failure.Severity >= FailureSeverity.High);
```

## Creating and consuming a result

There are a few ways to construct a `Result`. We'll indicate a few here, not listing all overloads:

```csharp
// constructing non-generic result, or a generic result holding value
Result.Ok();
Result.Ok(value);

// constructing a result from failure(s)
Result.Fail(failure);
Result.Fail(failures);
Result.Fail<T>(failure);
Result.Fail<T>(failures);

// static Try method which catches exceptions and produces Results
// one exception: The `OperationCanceledException` propagates to ensure proper cancelling is possible
Result.Try(action, onException);

// static Merge methods merging several non-generic, or generic results of same type T.
// produces a success when all results are successes.
// The value in the generic case is an IReadOnlyList<T> holding all values.
Result.Merge(first, second);
Result.Merge(results);

// implicit and explicit conversions
Result<string> fromValue = "value";
Result<string> fromFailure = failure;
Result plain = typedResult.DropValue();
```

A failed result has no value, and there is no `ValueOrDefault`. To leave the rails,
`Match` the result: exactly one branch runs, and only the success branch gets the value.

```csharp
return result.Match(
    onSuccess: order => Ok(order),
    onFailure: failures => Problem(failures));
```

That boundary — the controller, the consumer, the top of the handler — is the only place a result pipeline
should end. Everything before it stays inside the extensions and never touches the value directly.

## The opt-in: `BlissfulResults.CanThrow`

The operations that only make sense on one track live in the _unsafe namespace_
`BlissfulResults.CanThrow`, so a `using` of it marks the file as one that steps off the safe API.

| Member                                         | Throws when               | Safe alternative           |
| ---------------------------------------------- | ------------------------- | -------------------------- |
| `result.Value`                                 | the result failed         | `Match`                    |
| `result.Reshape<T>()` on `Result`              | the result succeeded      | `Produce`                  |
| `result.Reshape<TIn, TOut>()` on `Result<TIn>` | the result succeeded      | `Map`, `Bind`              |
| the same on `Task<Result<TIn>>`                | the result succeeded      | `Map`, `Bind`              |
| `Aggregators.SingleOrDefault(message)`         | several failures disagree | `FirstOrDefault`, `Concat` |

## Extension reference

Every method has overloads for synchronous and asynchronous receivers (`Result<T>` and
`Task<Result<T>>`) and for synchronous / asynchronous delegates, so they chain freely with or
without `await`. Only the essential shape is shown.

### Guarding & validation

**`Ensure`** — fails a successful result when its value does not satisfy a condition.

```csharp
GetOrder(id)
    .Ensure(order => order.Items.Count > 0, order => Failures.EmptyOrder(order.Id));
```

**`EnsureNotNull`** — fails on `null` and **narrows** `T?` to `T`.

```csharp
FindCustomer(id)
    .EnsureNotNull(() => Failures.NotFound(id));
```

**`EnsureOfType<TInput, TTarget>`** — the assertive, type-narrowing counterpart to `TapIfOfType` /
`DoIfOfType`: ensures the value is of `TTarget`, narrows to it, and otherwise fails.

### Transforming & producing values

**`Map`** — convert the value.

**`Append`** — run a function on the value and keep both, as a named tuple
`(PassedThrough, Produced)`. The function may return a plain value or a `Result`.

```csharp
GetAccount(id)
    .Append(account => account.Withdraw(amount))
    .Do(pair => _log.Info($"{pair.Produced} on {pair.PassedThrough.Id}"));
```

**`Produce`** — turn a non-generic `Result` into a `Result<T>` by attaching a value from a
factory, sync or async. The factory only runs on success.

### Branching & combining

**`Bind`** — forward value to the next may-fail step returning it's value.
**`Choose`** — bind to one of two branches depending on a condition.
**`Flatten`** — unwrap a nested `Result<Result<T>>`.

**`FirstSuccessful`** — evaluate links in order and return the first success. Each `Link` /
`LinkAsync` may carry a continuation condition: a predicate on the failed result deciding whether to
try the next link. Returns the result of the last link that ran.

```csharp
var result = await new[]
{
    new LinkAsync<Token>(() => ReadFromCache(key)),
    new LinkAsync<Token>(() => FetchFromIdp(key),
        ContinuationCondition: failed => failed.GetSeverity() < FailureSeverity.High),
}.FirstSuccessful();
```

### Side effects: `Do` vs. `Tap`

| Family    | Side effect signature   | Can the side effect fail?    | Effect on the chain                     |
| --------- | ----------------------- | ---------------------------- | --------------------------------------- |
| **`Do`**  | `Action` / `Func<Task>` | **No** — returns nothing     | Input is always forwarded untouched     |
| **`Tap`** | `Func<…, Result>`       | **Yes** — returns a `Result` | Side-effect failure turns the chain red |

### Side effects that cannot fail — `Do` family

`Do`, `DoIf` (only when a condition holds), `DoIfOfType<T, TTarget>` (only when the value is of
`TTarget`, passed narrowed).

### Side effects that may fail — `Tap` family

`Tap`, `TapIf`, `TapIfElse` (one of two may-fail side effects), `TapIfOfType<T, TTarget>`.

### Leaving the rails

**`Match`** — take the branch that applies and return a plain value: `onSuccess` gets the value (or
nothing, for `Result`), `onFailure` gets every failure.

### Failure handling

**`IfFailed`** — the mirror of `Do`: runs only on the failure track, receives the failures, and
forwards them unchanged. It returns nothing, so it cannot accidentally swallow or rescue a failure.

```csharp
await Process(command)
    .IfFailed(failures => _log.Warn(failures[0].ToString()));
```

## Comparison with FluentResults

This library grew out of a set of extension methods on top of [FluentResults](https://github.com/altmann/FluentResults).
When designing our own `Result` type, however, we took a critical look at which features we really used and trimmed the others. Most notably,

- our result type does not have reasons (successes/failures), but only failures. In the success-case we only care about the value `T`
- we use a stronly typed failure, which makes decoupled error handling much easier as one does not have to look up errors by string in some metadata dictionary, but instead, has type-safe methods / property getters and can rely on the existence of certain data.
- we disencourage accessing `Value` and nudge the consumer to a railway-oriented style

|                        | FluentResults                                                | BlissfulResults                                                                                               |
| ---------------------- | ------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------- |
| Failure data           | `IError` + `Dictionary<string, object> Metadata`             | one `Failure` with known properties and typed slots                                                           |
| Reasons                | errors _and_ successes, nested; a failure can hold successes | failures only, on the failure track only                                                                      |
| Equality               | by reference                                                 | by value, so a test can assert against an expected failure                                                    |
| Origin                 | not recorded                                                 | file, line and assembly captured automatically, plus the trace id                                             |
| Peeking                | `ValueOrDefault` on a failed result                          | not offered; `Match` instead                                                                                  |
| Extensions             | `Bind`, `Map`, `Try`, `Merge`; async mostly for `Bind`       | those, and additionally `Ensure`, `Tap`, `Do`, `Choose`, `Append`, `Match`, `IfFailed`, …, all sync and async |
| `Try` and cancellation | an `OperationCanceledException` becomes a failure            | rethrown                                                                                                      |

## Migrating from FluentResults

Mechanical:

| FluentResults             | BlissfulResults                                      |
| ------------------------- | ---------------------------------------------------- |
| `using FluentResults`     | `using BlissfulResults` (+ `.Extensions`)            |
| `IsFailed`                | `IsFailure`                                          |
| `.Errors`                 | `.Failures`                                          |
| `IError`, `Error`         | `Failure`                                            |
| `error.Metadata["Title"]` | `failure.Title`                                      |
| `ExceptionalError`        | `Failure.Exception` / `FailureBuilder.WithException` |

Needs judgement:

- **`ValueOrDefault`** is gone. Each call site either branches on `IsSuccess` honestly, or is a guard
  that was missing.
- **The success-reason channel** (`WithSuccess`, `HasSuccess`, `Success` subclasses) is gone. What
  those carried is a value, and belongs in the success track.
- **Custom `Error` subclasses** become error codes, or typed slots.
- **Open metadata from another system** (say, an upstream RPC error) becomes one typed slot holding
  a dictionary, declared at the boundary that reads it — labelled as foreign data rather than
  becoming the shape of every failure.

## License

[MIT](https://github.com/SINC-GmbH/BlissfulResults/blob/main/LICENSE) © SINC GmbH
