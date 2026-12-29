# BlissfulResults

_Fluent railway-oriented error handling that focuses on the happy path._

`Result` types for .NET, with fluent railway-extensions and an opinionated, **strongly typed failure**.

- Targets `net10.0` (C# 14).
- **Zero dependencies.**

## Installation

```shell
dotnet add package BlissfulResults
```

Then add `using BlissfulResults;` for the result types, and `using BlissfulResults.Extensions;` for the extensions.

## Contents

- [Why another result library?](#why-another-result-library)
  - [Example](#example)
- [Railway-oriented result model](#railway-oriented-result-model)
- [Opinionated Failures](#opinionated-failures)
  - [The `Failure`](#the-failure)
  - [Extension of the Failure](#extension-of-the-failure)
  - [Reading across a result's failures](#reading-across-a-results-failures)
- [Creating and consuming a result](#creating-and-consuming-a-result)
- [The opt-in: `BlissfulResults.CanThrow`](#the-opt-in-blissfulresultscanthrow)
- [Composition via Extensions](#composition-via-extensions)
- [Comparison with FluentResults](#comparison-with-fluentresults)
  - [Benchmarks](#benchmarks)
- [Migratind from FluentResults](#migratidg-from-fluentresults)
- [Contributing](#contributing)
- [License](#license)

## Why another result library?

Actually, we never set out to write one. We used [FluentResults](https://github.com/altmann/FluentResults) for several years in a large project. It
works fine, but the library does not offer much in terms of composing the results, apart from `map` and `bind`. In order not to clutter the codebase
with repetitive glue code and obscure the business logic when orchestrating result-returning functions, we developed
[extensions](#composition-via-extensions), which allow us to focus on the actual logic and not on the failure track.

In this process, we realized that we _don't need_ all the features of the result type from _FluentResults_ (e.g., success reasons) and also, we
wanted control over its release cycle.

More importantly, FluentResults itself has some pitfalls. For example, accessing the `Value` property of a result requires the consumer to make
sure it is a success beforehand, otherwise it throws, which is a bit ironic for a results library. We did not want any such implicit burden to be
carried by the developer and strictly banished all possibly throwing code to an [unsafe namespace](#the-opt-in-blissfulresultscanthrow). Apart
from rejecting `null` arguments, nothing else in the library throws.

On the other hand, we _did want_ to deliver some developer guidance on writing failures so that they have a uniform shape
across our entire platform, which FluentResults does not provide.

Hence _BlissfulResults_: a simplified, safe result type with an opinionated, yet extensible failure type, and lots of combinators to compose
business logic pipelines to your heart's desire.

### Example

Let us illustrate the claims above with a fictional example of **sending the bill for a customer's open order:**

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

The failures in the pipeline are plain factory methods
that use the [failure builder](#opinionated-failures):

```csharp
static class Failures
{
    public static readonly ErrorCode UnknownCustomerCode = new("CUS-0001");
    public static readonly ErrorCode BlockedCode = new("CUS-0002");

    public static Failure UnknownCustomer(CustomerId id)
        => FailureBuilder
            .For(UnknownCustomerCode, "Unknown customer")
            .WithDetails($"No customer exists with id {id}.")
            .WithSeverity(FailureSeverity.Low)
            .Build();

    public static Failure Blocked(Customer customer)
        => FailureBuilder
            .For(BlockedCode, "Customer is blocked")
            .WithDetails($"Customer {customer.Id} is blocked and cannot be billed.")
            .WithSeverity(FailureSeverity.Normal)
            .Build();
}
```

`Blocked` takes the value that failed the check, so `Ensure` can be handed the method group directly.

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

public static Failure OrderNotFound(OrderId id)
    => FailureBuilder
        .For(OrderNotFound, "Order not found")
        .WithDetails($"No order exists with id {id.Value}.")
        .WithSeverity(FailureSeverity.Low)
        .Build();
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
    public FailureOrigin Origin       { get; }   // file and line — automatically
}
```

`ErrorCode` is a small record wrapping the code's string.
`Failure` is immutable and compares by value, so a test can assert against an expected failure.
`Result` and `Result<T>` compare by value too: equal values, or equal failures in the same order.
`Origin` and `TraceId` are deliberately left out of equality: they record _where_ and _during
which request_ a failure was made, not _what_ went wrong.

`ToString()` renders a failure with everything it carries, for logs and diagnostics. For the failure built above it gives:

```text
ORD-1042: Order not found
  Details: No order exists with id 4711.
  Severity: Low
  Origin: /src/Orders/OrderService.cs:57
```

Properties that are not set (here `TraceId` and `Exception`) are left out, and [custom properties](#extension-of-the-failure) are
listed under their label. A failed result's `ToString()` lists all of its failures this way.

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
    .Build();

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
result.GetTitle();              // the single title, "Multiple failures", or null
result.GetDetails();            // the details, a bulleted list of several, or null
result.GetSeverity();           // the worst severity present
result.GetException();          // the single exception, or an AggregateException
result.GetTraceId();            // the single trace id, or null when they disagree or none is set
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

// constructing a result from one or more failures
Result.Fail(failure);
Result.Fail(first, second, third);
Result.Fail<T>(failure);
Result.Fail<T>(first, second);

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

Generic code that only knows the result as a type parameter, such as a pipeline behaviour, creates a failed one
through `IFailable<TSelf>`, which both result types implement:

```csharp
static TResponse Reject<TResponse>(Failure failure)
    where TResponse : ResultBase, IFailable<TResponse>
    => TResponse.FromFailure(failure);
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

| Member                                         | Throws when               | Safe alternative              |
| ---------------------------------------------- | ------------------------- | ----------------------------- |
| `result.Value`                                 | the result failed         | `Match`                       |
| `result.Reshape<T>()` on `Result`              | the result succeeded      | `Produce`                     |
| `result.Reshape<TIn, TOut>()` on `Result<TIn>` | the result succeeded      | `Map`, `Bind`                 |
| the same on `Task<Result<TIn>>`                | the result succeeded      | `Map`, `Bind`                 |
| `Aggregators.SingleOrDefault(message)`         | several failures disagree | `FirstOrDefault`, `Concat`    |
| `Result.Fail(failures)` from a collection      | the collection is empty   | provide head, tail explicitly |
| `Result.Fail<T>(failures)` from a collection   | the collection is empty   | provide head, tail explicitly |

## Composition via Extensions

The extensions are the building blocks that handle the composition and chaining of methods, both result-returning and plain ones, allowing for a
focus on the noise- and boiler-plate-free happy-path of complex application logic flows.

They cover `BlissfulResults.Extensions` guarding (`Ensure`, `EnsureNotNull`, `EnsureOfType`),
transforming (`Map`, `Append`, `Produce`), branching (`Bind`, `Choose`, `Flatten`, `FirstSuccessful`),
side effects that cannot fail (`Do`, `DoIf`, `DoIfOfType`) or may fail (`Tap`, `TapIf`, `TapIfElse`,
`TapIfOfType`), failure handling (`IfFailed`) and leaving the rails (`Match`).

Every one of them, with its overloads, behaviour and an example, is documented in the
[extension reference](https://github.com/SINC-GmbH/BlissfulResults/blob/main/docs/extensions.md).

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
| Origin                 | not recorded                                                 | file and line captured automatically, plus the trace id                                                       |
| Peeking                | `ValueOrDefault` on a failed result                          | not offered; `Match` instead                                                                                  |
| Extensions             | `Bind`, `Map`, `Try`, `Merge`; async mostly for `Bind`       | those, and additionally `Ensure`, `Tap`, `Do`, `Choose`, `Append`, `Match`, `IfFailed`, …, all sync and async |
| `Try` and cancellation | an `OperationCanceledException` becomes a failure            | rethrown                                                                                                      |

### Benchmarks

Mean time and allocated memory per operation. The last two columns are relative to FluentResults, so lower is better.

<!-- benchmarks:start (generated by scripts/update-benchmarks.cs, do not edit) -->

**Creating and composing results**

| Operation                  | FluentResults 3.16.0 | BlissfulResults |  Time | Memory |
| -------------------------- | -------------------: | --------------: | ----: | -----: |
| Ok                         |      24.7 ns / 112 B |   6.8 ns / 40 B | 0.27× |  0.36× |
| Fail with existing failure |      30.9 ns / 120 B |  15.3 ns / 72 B | 0.50× |  0.60× |
| Fail with new failure      |      73.7 ns / 408 B | 46.4 ns / 320 B | 0.63× |  0.78× |
| Map success                |      61.8 ns / 256 B |   7.6 ns / 40 B | 0.12× |  0.16× |
| Map failure                |     103.9 ns / 344 B |   9.2 ns / 40 B | 0.09× |  0.12× |
| Three binds, success       |     252.0 ns / 960 B | 24.4 ns / 120 B | 0.10× |  0.12× |
| Three binds, failure       |     175.5 ns / 624 B | 22.5 ns / 120 B | 0.13× |  0.19× |

**Reading failure data**

| Operation                             | FluentResults 3.16.0 | BlissfulResults |  Time | Memory |
| ------------------------------------- | -------------------: | --------------: | ----: | -----: |
| Read custom property of failure/error |         4.7 ns / 0 B |    5.6 ns / 0 B | 1.18× |      – |
| Check result for error code           |     141.2 ns / 360 B |   6.5 ns / 24 B | 0.05× |  0.07× |
| Read custom property from result      |      97.1 ns / 224 B | 74.5 ns / 152 B | 0.77× |  0.68× |

_Measured on 2026-12-28 with BenchmarkDotNet 0.15.8 on .NET 10.0.16, Linux Ubuntu 24.04.5 LTS (Noble Numbat), Intel Core Ultra 9 285H (16 cores)._

<!-- benchmarks:end -->

Note that a new failure also records its file, line and trace id, which a FluentResults error does not.

In FluentResults, both the error code and the custom property are stored in `Metadata` and read by string key. In BlissfulResults, the
error code is a regular property of the failure, and [custom properties](#extension-of-the-failure) are looked up by their type.

Part of the gain in looking up properties on results likely comes from the decision to not have _Reasons_ (which also can be successes) on blissful results, but ony failures.
Hence the aggregation is faster.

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

## Contributing

See [CONTRIBUTING.md](https://github.com/SINC-GmbH/BlissfulResults/blob/main/CONTRIBUTING.md) for how to build, test, benchmark and release the library.

## License

[MIT](https://github.com/SINC-GmbH/BlissfulResults/blob/main/LICENSE) © SINC GmbH
