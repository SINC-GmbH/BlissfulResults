# BlissfulResults

_Fluent railway-oriented error handling that focuses on the happy path._

`Result` types for .NET, with an opinionated, **strongly typed failure**.

- Targets `net10.0` (C# 14).
- **Zero dependencies.**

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

The steps area almost verbatim translated to code, none of them checks for explicitly for success or failure. When a step fails,
the remaining steps are skipped and its failure travels to the end (with the exception of IfFailed, which peeks teh failure).
Synchronous and asynchronous steps mix freely: `Find`, `GetOpenOrder`, `Request` and `Send` are asynchronous, the rest not.

## Opinionated Failures

Every failure in this library has the same shape — an error code, a title, a detail, a severity, a
trace id, an origin — because in our practical experience, many consumers needed exactly those kind of information.
Failure data specific to one domain and use-case can be added type-safely with custon generic `FailureProperties`.
There is no open metadata dictionary, no string keys, and nothing to mistype.

The only way to create a failure is via a provided builder:

```csharp
public static readonly ErrorCode OrderNotFound = new("ORD-1042");

return FailureBuilder
    .For(OrderNotFound, "Order not found")
    .WithDetails($"No order exists with id {orderId}.")
    .WithSeverity(FailureSeverity.Low)
    .BuildResult<Order>();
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
| Combinators            | `Bind`, `Map`, `Try`, `Merge`; async mostly for `Bind`       | those, and additionally `Ensure`, `Tap`, `Do`, `Choose`, `Append`, `Match`, `IfFailed`, …, all sync and async |
| `Try` and cancellation | an `OperationCanceledException` becomes a failure            | rethrown                                                                                                      |

## Mental model

A `Result` / `Result<T>` is on one of two tracks: **success** (carries a value) or **failure**
(carries at least one `Failure`).

Every combinator follows the same contract:

- On a **failed** input, the operation is **skipped** and the failures are forwarded unchanged.
- On a **successful** input, the operation runs.

Because of this you rarely branch by hand. You describe the happy path and let failures
short-circuit.

## The failure

```csharp
public sealed class Failure
{
    public ErrorCode ErrorCode        { get; }   // required
    public string  Title              { get; }   // required
    public string  Detail             { get; }
    public FailureSeverity Severity   { get; }   // Unspecified | Low | Normal | High | Critical
    public string? TraceId            { get; }   // from Activity.Current, automatically
    public Exception? Exception       { get; }
    public FailureOrigin Origin       { get; }   // assembly, file, line — automatically
}
```

`ErrorCode` is a small record wrapping the code's string. There is no conversion from `string`, so
a code cannot be swapped with a title: declare each one once, as a static field, and pass that.

`Failure` is immutable and compares by value, so a test can assert against an expected failure.
`Origin` and `TraceId` are deliberately left out of equality: they record _where_ and _during
which request_ a failure was made, not _what_ went wrong.

### Reading across a result's failures

A result may carry several failures, so the aggregating reads live on the result:

```csharp
result.GetErrorCode();          // the single code, ErrorCode.Multiple, or ErrorCode.None
result.GetDetails();            // the single detail, or a bulleted list
result.GetSeverity();           // the worst severity present
result.GetException();          // the single exception, or an AggregateException
result.HasErrorCode(OrderNotFound);
result.FindFailure(OrderNotFound);
result.HasFailure(failure => failure.Severity >= FailureSeverity.High);
```

### The extension point: typed slots

When a failure has to carry something this library does not model, declare it as a property type
instead of inventing a metadata key:

```csharp
public sealed record ObjectIdProperty(string Value) : IFailureProperty<ObjectIdProperty, string>
{
    public static Func<IEnumerable<string>, string?> Aggregator => Aggregators.FirstOrDefault<string>();
}

var failure = FailureBuilder.For(OrderNotFound, "Not found")
    .WithProperty<ObjectIdProperty, string>(new ObjectIdProperty(id))
    .BuildFailure();

var objectId = failure.GetProperty<ObjectIdProperty, string>();  // string?
var acrossAll = result.GetProperty<ObjectIdProperty, string>();  // aggregated over all failures
```

The type is the slot's identity: two property types are always two slots, and there is no string
key to mistype or to share by accident. Reading a slot means naming its type. There is no indexer,
no `TryGetValue`, and no enumeration of the underlying store.

`failure.ToString()` shows a slot under the type name without its `Property` suffix
(`ObjectId: order-7`); declare `public static string Label => "…";` to show it under another name. `Aggregators` ships `FirstOrDefault`, `MaxOrDefault` and `Concat`; a
`SingleOrDefault` that throws when several failures disagree is opt-in through
[`BlissfulResults.CanThrow`](#the-opt-in-blissfulresultscanthrow).

## Creating and consuming a result

```csharp
Result.Ok();                    Result.Ok(value);
Result.Fail(failure);           Result.Fail<T>(failure);       // and IEnumerable<Failure>
Result.Try(action, onException);                               // also Func<T>, Func<Task>, Func<Task<T>>
Result.Merge(first, second);    Result.Merge(results);          // Result<IReadOnlyList<T>> for Result<T>

Result<string> fromValue = "value";      // implicit
Result<string> fromFailure = failure;    // implicit
Result plain = typedResult.DropValue();   // keeps only the track
```

`Result.Try` turns a thrown exception into the failure `onException` maps it to. An
`OperationCanceledException` is rethrown instead, since cancellation means stop, not failure.

A failed result has no value to look at, and there is no `ValueOrDefault`. To leave the rails,
`Match` the result: exactly one branch runs, and only the success branch gets the value.

```csharp
return result.Match(
    onSuccess: order => Ok(order),
    onFailure: failures => Problem(failures));
```

That boundary — the controller, the consumer, the top of the handler — is the only place a pipeline
should end. Everything before it stays inside the combinators and never touches the value directly.

### The opt-in: `BlissfulResults.CanThrow`

Everything in `BlissfulResults` and `BlissfulResults.Extensions` is safe: no member throws because a
result is on the wrong track. The operations that only make sense on one track live in
`BlissfulResults.CanThrow`, so a `using` of it marks the file as one that steps off the safe API.
The one exception is the library boundary: every public member throws an `ArgumentNullException`
when handed a `null` it does not accept, since that is a bug in the calling code, not a failure.

| Member                                         | Throws when               | Safe alternative           |
| ---------------------------------------------- | ------------------------- | -------------------------- |
| `result.Value`                                 | the result failed         | `Match`                    |
| `result.Reshape<T>()` on `Result`              | the result succeeded      | `Produce`                  |
| `result.Reshape<TIn, TOut>()` on `Result<TIn>` | the result succeeded      | `Map`, `Bind`              |
| the same on `Task<Result<TIn>>`                | the result succeeded      | `Map`, `Bind`              |
| `Aggregators.SingleOrDefault(message)`         | several failures disagree | `FirstOrDefault`, `Concat` |

`Value` throws with every failure in its message. Re-shaping a generic result names both value
types, e.g. `result.Reshape<string, int>()`.

## The two side-effect families: `Do` vs. `Tap`

The single most important distinction in the package.

| Family    | Side effect signature   | Can the side effect fail?    | Effect on the chain                     |
| --------- | ----------------------- | ---------------------------- | --------------------------------------- |
| **`Do`**  | `Action` / `Func<Task>` | **No** — returns nothing     | Input is always forwarded untouched     |
| **`Tap`** | `Func<…, Result>`       | **Yes** — returns a `Result` | Side-effect failure turns the chain red |

Rule of thumb: writing a log line, firing an event, mutating a tracked entity → **`Do`**.
Persisting, validating, calling something that can reject → **`Tap`**.

## Extension reference

Every method has overloads for synchronous and asynchronous receivers (`Result<T>` and
`Task<Result<T>>`) and for synchronous / asynchronous delegates, so they chain freely with or
without `await`. Only the essential shape is shown.

### Guarding & validation

**`Ensure`** — fails a successful result when its value does not satisfy a condition.

```csharp
GetOrder(id).Ensure(order => order.Items.Count > 0, order => Failures.EmptyOrder(order.Id));
```

**`EnsureNotNull`** — fails on `null` and **narrows** `T?` to `T`.

```csharp
FindCustomer(id)                                  // Result<Customer?>
    .EnsureNotNull(() => Failures.NotFound(id));  // Result<Customer>
```

**`EnsureOfType<TInput, TTarget>`** — the assertive, type-narrowing counterpart to `TapIfOfType` /
`DoIfOfType`: ensures the value is of `TTarget`, narrows to it, and otherwise fails.

### Transforming & producing values

**`Map`** — convert the value.

**`Append`** — run a function on the value and keep both, as a named tuple
`(PassedThrough, Produced)`. The function may return a plain value or a `Result`.

```csharp
GetAccount(id)
    .Append(account => account.Withdraw(amount))   // Result<(Account PassedThrough, Receipt Produced)>
    .Do(pair => _log.Info($"{pair.Produced} on {pair.PassedThrough.Id}"));
```

**`Produce`** — turn a non-generic `Result` into a `Result<T>` by attaching a value from a
factory, sync or async. The factory only runs on success.

### Branching & combining

**`Bind`** — continue with the next may-fail step. **`Choose`** — bind to one of two branches
depending on a condition. **`Flatten`** — unwrap a nested `Result<Result<T>>`.

**`FirstSuccessful`** — evaluate links in order and return the first success. Each `Link` /
`LinkAsync` may carry a continuation condition: a predicate on the failed result deciding whether to
try the next link.

```csharp
var result = await new[]
{
    new LinkAsync<Token>(() => ReadFromCache(key)),
    new LinkAsync<Token>(() => FetchFromIdp(key),
        ContinuationCondition: failed => failed.GetSeverity() < FailureSeverity.High),
}.FirstSuccessful();
```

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
await Process(command).IfFailed(failures => _log.Warn(failures[0].ToString()));
```

## A complete example

A handler that approves an order. It must load the order in its base type, assert it has been
submitted, approve it (which produces a new entity but can fail), swap the entities in the
repository, write an audit entry, persist, and return the read model.

```csharp
public Task<Result<OrderDetails>> HandleAsync(Command command, CancellationToken ct)
    => _repository
        .GetOrderAsync(command.OrderId, ct)
        .EnsureOfType<Order, SubmittedOrder>(
            order => Failures.OrderNotSubmitted(order.Id))
        .Append(submitted => submitted.Approve(_timeProvider))
        .Do(pair => _repository.ReplaceEntity(pair.PassedThrough, pair.Produced, ct))
        .Do(pair => WriteAuditEntry(command, pair.Produced, ct))
        .Tap(pair => _repository.SaveChangesAsync(pair.Produced, ct))
        .Bind(_ => _queries.GetOrderDetails(command.OrderId, ct));
```

Each step reads as one line: guard, derive, two safe side effects, one fallible side effect, one
bind. Written by hand the same logic needs five `IsFailure` checks, three failure re-shapes, a manual
cast and a temporary for every intermediate value — and it is easy to get subtly wrong.

## Migrating from FluentResults

Mechanical:

| FluentResults             | BlissfulResults                                     |
| ------------------------- | --------------------------------------------------- |
| `using FluentResults`     | `using BlissfulResults` (+ `.Extensions`)           |
| `IsFailed`                | `IsFailure`                                         |
| `.Errors`                 | `.Failures`                                         |
| `IError`, `Error`         | `Failure`                                           |
| `error.Metadata["Title"]` | `failure.Title`                                     |
| `ExceptionalError`        | `Failure.Exception` / `FailureBuilder.ForException` |
| `ValidationError`         | a consumer-defined `IFailureProperty`               |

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

[MIT](LICENSE) © SINC GmbH
