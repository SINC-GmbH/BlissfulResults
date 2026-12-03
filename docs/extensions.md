# Extension reference

All extensions live in the `BlissfulResults.Extensions` namespace:

```csharp
using BlissfulResults;
using BlissfulResults.Extensions;
```

## Contents

- [How every extension behaves](#how-every-extension-behaves)
- [Overview](#overview)
- [Guarding & validation](#guarding--validation)
  - [`Ensure`](#ensure)
  - [`EnsureNotNull`](#ensurenotnull)
  - [`EnsureOfType`](#ensureoftype)
- [Transforming & producing values](#transforming--producing-values)
  - [`Map`](#map)
  - [`Append`](#append)
  - [`Produce`](#produce)
  - [`DropValue`](#dropvalue)
- [Branching & combining](#branching--combining)
  - [`Bind`](#bind)
  - [`Choose`](#choose)
  - [`Flatten`](#flatten)
  - [`FirstSuccessful`](#firstsuccessful)
- [Side effects: `Do` vs. `Tap`](#side-effects-do-vs-tap)
- [Side effects that cannot fail: the `Do` family](#side-effects-that-cannot-fail-the-do-family)
  - [`Do`](#do)
  - [`DoIf`](#doif)
  - [`DoIfOfType`](#doifoftype)
- [Side effects that may fail: the `Tap` family](#side-effects-that-may-fail-the-tap-family)
  - [`Tap`](#tap)
  - [`TapIf`](#tapif)
  - [`TapIfElse`](#tapifelse)
  - [`TapIfOfType`](#tapifoftype)
- [Failure handling](#failure-handling)
  - [`IfFailed`](#iffailed)
- [Leaving the rails](#leaving-the-rails)
  - [`Match`](#match)
- [Entering the rails](#entering-the-rails)
  - [`Result.Try`](#resulttry)

## How every extension behaves

**The railway contract.** On a failed input, an extension does not run any of the delegates you pass
it. It forwards the input's failures unchanged, re-typed to the extension's result type where
necessary. On a successful input, the extension runs. The only exception is [`IfFailed`](#iffailed),
which exists to run on the failure track.

**Synchronous and asynchronous, freely mixed.** Every extension has overloads for

- a synchronous receiver (`Result` / `Result<T>`) and an awaitable one (`Task<Result>` /
  `Task<Result<T>>`), and
- synchronous and asynchronous delegates (`Func<T, TOut>` and `Func<T, Task<TOut>>`, and so on).

As soon as anything in a step is asynchronous, the step returns a `Task`, and the next extension
picks it up as its receiver. A chain therefore needs a single `await`, at its end. Overloads that
take several delegates (a condition plus branches, say) accept every combination of synchronous and
asynchronous ones. The signatures below show the synchronous shape only.

**Asynchronous overloads are `async`.** An exception thrown by one of your delegates, even before
its first `await`, ends up in the returned task, not at the call. `ConfigureAwait(false)` is used
throughout.

**Null arguments.** Every extension checks its receiver and delegates and throws an
`ArgumentNullException` for a `null` one. It is the only exception an extension throws itself. In an
asynchronous overload, it surfaces when the task is awaited.

## Overview

| Extension | On a successful input | Changes the value type? |
| --- | --- | --- |
| [`Ensure`](#ensure) | fails when the value does not satisfy a condition | no |
| [`EnsureNotNull`](#ensurenotnull) | fails on `null` | `T?` → `T` |
| [`EnsureOfType`](#ensureoftype) | fails unless the value is of a subtype | `T` → `TTarget` |
| [`Map`](#map) | converts the value | `T` → `TOut` |
| [`Append`](#append) | produces a second value, keeps both | `T` → `(T, TNew)` |
| [`Produce`](#produce) | attaches a value to a `Result` | `Result` → `Result<T>` |
| [`DropValue`](#dropvalue) | drops the value | `Result<T>` → `Result` |
| [`Bind`](#bind) | continues with the next may-fail step | to the step's type |
| [`Choose`](#choose) | continues with one of two may-fail steps | to the steps' type |
| [`Flatten`](#flatten) | unwraps a nested result | `Result<Result<T>>` → `Result<T>` |
| [`FirstSuccessful`](#firstsuccessful) | (on a sequence of attempts) the first attempt that succeeds | — |
| [`Do`](#do), [`DoIf`](#doif), [`DoIfOfType`](#doifoftype) | runs a side effect that cannot fail | no |
| [`Tap`](#tap), [`TapIf`](#tapif), [`TapIfElse`](#tapifelse), [`TapIfOfType`](#tapifoftype) | runs a side effect that may fail | no |
| [`IfFailed`](#iffailed) | nothing: runs a side effect on the **failure** track | no |
| [`Match`](#match) | leaves the rails with a plain value | to a plain `TOut` |

## Guarding & validation

### `Ensure`

```csharp
Result<T> Ensure(Func<T, bool> condition, Func<T, Failure> onFailure)
```

Fails a successful result when its value does not satisfy `condition`. `onFailure` receives the
offending value, so the failure can describe it. A value that satisfies the condition is forwarded
unchanged. The condition may be asynchronous (`Func<T, Task<bool>>`).

```csharp
GetOrder(id)
    .Ensure(order => order.Lines.Count > 0, order => Failures.EmptyOrder(order.Id));
```

### `EnsureNotNull`

```csharp
Result<T> EnsureNotNull(Func<Failure> onFailure)     // on Result<T?>
```

Fails a successful result whose value is `null`, and **narrows** the type from `T?` to `T`, so the
rest of the chain works with a non-nullable value. `onFailure` takes no argument, since the value
it would get is `null`.

```csharp
FindCustomer(id)                                     // Result<Customer?>
    .EnsureNotNull(() => Failures.UnknownCustomer(id)) // Result<Customer>
    .Map(customer => customer.Name);
```

### `EnsureOfType`

```csharp
Result<TTarget> EnsureOfType<TTarget>(Func<T, Failure> onFailure)   // where TTarget : T
```

Fails a successful result whose value is not a `TTarget`, and **narrows** the type to `TTarget`.
It is the assertive counterpart of [`DoIfOfType`](#doifoftype) and [`TapIfOfType`](#tapifoftype),
which skip a value of another type instead of failing. A `null` value is not of any type, so it
fails too.

```csharp
GetPayment(id)                                                       // Result<Payment>
    .EnsureOfType<CardPayment>(payment => Failures.NotACardPayment(payment.Id))
    .Map(card => card.MaskedNumber);
```

## Transforming & producing values

### `Map`

```csharp
Result<TOut> Map<TOut>(Func<T, TOut> map)
```

Converts the value. The mapping cannot fail: when converting can go wrong, use [`Bind`](#bind)
with a function returning a `Result` instead.

```csharp
GetCustomer(id)
    .Map(customer => new CustomerDto(customer.Id, customer.Name));
```

### `Append`

```csharp
Result<(T PassedThrough, TNew Produced)> Append<TNew>(Func<T, TNew> function)
Result<(T PassedThrough, TNew Produced)> Append<TNew>(Func<T, Result<TNew>> function)
```

Runs a function on the value and keeps **both**: the input value and what the function produced,
as a named tuple. Use it instead of `Map` or `Bind` when a later step still needs the original
value. The function may return a plain value or a `Result`; when it returns a failed `Result`, the
chain fails with its failures.

```csharp
GetAccount(id)
    .Append(account => account.Withdraw(amount))   // Result<(Account PassedThrough, Receipt Produced)>
    .Do(pair => _log.Info($"{pair.Produced} on {pair.PassedThrough.Id}"));
```

### `Produce`

```csharp
Result<T> Produce<T>(Func<T> value)          // on Result
```

Turns a non-generic `Result` into a `Result<T>` by attaching a value from a factory. The factory
only runs on success, so it can be expensive or have effects. The factory may be asynchronous.

```csharp
ValidateCommand(command)                     // Result
    .Produce(() => new Order(command.CustomerId, command.Lines));
```

### `DropValue`

```csharp
Result DropValue()                           // on Result<T> and Task<Result<T>>
```

Drops the value, keeping only success or failure. Useful at a boundary that only cares whether
something worked. On `Result<T>` itself it is a member; the extension adds it to
`Task<Result<T>>`.

## Branching & combining

### `Bind`

```csharp
Result<TOut> Bind<TOut>(Func<T, Result<TOut>> next)   // on Result<T>
Result       Bind(Func<T, Result> next)               // on Result<T>, drops the value
Result       Bind(Func<Result> next)                  // on Result
Result<TOut> Bind<TOut>(Func<Result<TOut>> next)      // on Result
```

Continues with the next may-fail step: on success, it passes the value to `next` and returns
whatever `next` returns, success or failure. This is the workhorse of a railway chain. On a
non-generic `Result`, `next` takes no argument.

```csharp
GetCustomer(id)
    .Bind(customer => _orders.GetOpenOrder(customer.Id))
    .Bind(order => order.CreateBill());
```

### `Choose`

```csharp
Result<TOut> Choose<TOut>(
    Func<T, bool> condition,
    Func<T, Result<TOut>> ifTrue,
    Func<T, Result<TOut>> ifFalse)
```

Binds to one of two may-fail steps, depending on a condition on the value. Exactly one branch runs.
The condition and either branch may be asynchronous, in any combination.

```csharp
GetOrder(id)
    .Choose(
        order => order.IsExpress,
        order => _courier.Ship(order),
        order => _post.Ship(order));
```

### `Flatten`

```csharp
Result<T> Flatten()                          // on Result<Result<T>>
Task<Result<T>> Flatten()                    // on Result<Task<Result<T>>>
```

Unwraps a nested result: a successful outer result yields its inner result, success or failure; a
failed outer result keeps its failures. Nesting usually comes from a `Map` whose function returns a
`Result`; using [`Bind`](#bind) in the first place avoids it.

### `FirstSuccessful`

```csharp
Result<T> FirstSuccessful()                  // on IEnumerable<Link<T>>
Task<Result<T>> FirstSuccessful()            // on IEnumerable<LinkAsync<T>>
```

Tries a sequence of alternatives in order and returns the first one that succeeds. Use it for
fallbacks: a cache before a remote call, a primary before a secondary source.

Each attempt is a `Link` (or `LinkAsync` for asynchronous attempts, and `Link<T>` / `LinkAsync<T>`
for generic results). A link holds the `Attempt` to run, and optionally a `ContinuationCondition`:
a predicate on the link's failed result that decides whether to try the next link at all. Without
one, the chain always carries on.

- The links are tried lazily, one after the other. Once one succeeds, the remaining ones never run.
- When none succeeds, the result carries **every failure collected** from the links that ran.
- When a continuation condition returns `false`, the chain stops there, again with the failures
  collected so far.
- An empty sequence of links fails with the error code `ResultFailures.NoLinksProvidedErrorCode`.
  The failure's origin is the line that called `FirstSuccessful`.

```csharp
var token = await new[]
{
    new LinkAsync<Token>(() => ReadFromCache(key)),
    new LinkAsync<Token>(
        () => FetchFromIdp(key),
        ContinuationCondition: failed => failed.GetSeverity() < FailureSeverity.High),
    new LinkAsync<Token>(() => FetchFromBackupIdp(key)),
}.FirstSuccessful();
```

Here, the backup is only tried when the main identity provider failed with less than high severity.

## Side effects: `Do` vs. `Tap`

A side effect runs on the value but does not change it: the input result is forwarded. The two
families differ in whether the side effect can fail.

| Family | Side effect signature | Can the side effect fail? | Effect on the chain |
| --- | --- | --- | --- |
| **`Do`** | `Action<T>` / `Func<T, Task>` | **No**: returns nothing | the input is always forwarded untouched |
| **`Tap`** | `Func<T, Result>` / `Func<T, Task<Result>>` | **Yes**: returns a `Result` | a failing side effect turns the chain red |

Rule of thumb: writing a log line, firing an event, mutating a tracked entity → **`Do`**.
Persisting, validating, calling something that can reject → **`Tap`**.

## Side effects that cannot fail: the `Do` family

### `Do`

```csharp
Result<T> Do(Action<T> sideEffect)
Result    Do(Action sideEffect)                      // on Result
```

Runs a side effect on the value and forwards the input result untouched. The side effect returns
nothing, so it cannot fail the chain.

```csharp
CreateBill(order)
    .Do(bill => _log.Info($"Created bill {bill.Number}"));
```

### `DoIf`

```csharp
Result<T> DoIf(Func<T, bool> condition, Action<T> sideEffect)
```

Runs the side effect only when the value satisfies `condition`. The input is forwarded either way.

```csharp
CreateBill(order)
    .DoIf(bill => bill.Total > 10_000, bill => _metrics.CountLargeBill());
```

### `DoIfOfType`

```csharp
Result<T> DoIfOfType<TTarget>(Action<TTarget> sideEffect)   // where TTarget : T
```

Runs the side effect only when the value is a `TTarget`, and hands it over already narrowed. A value
of another type, or `null`, is skipped. The input is forwarded either way.

```csharp
GetPayment(id)
    .DoIfOfType<CardPayment>(card => _log.Info($"Card payment {card.MaskedNumber}"));
```

## Side effects that may fail: the `Tap` family

### `Tap`

```csharp
Result<T> Tap(Func<T, Result> sideEffect)
Result    Tap(Func<Result> sideEffect)                      // on Result
```

Runs a may-fail side effect on the value. When it succeeds, the input result is forwarded with its
value. When it fails, the chain fails with the side effect's failures.

```csharp
CreateBill(order)
    .Tap(bill => _mailer.Send(bill));            // Send returns a Result
```

### `TapIf`

```csharp
Result<T> TapIf(Func<T, bool> condition, Func<T, Result> sideEffect)
```

Runs the may-fail side effect only when the value satisfies `condition`. When the condition does not
hold, the input is forwarded as if the side effect had succeeded.

```csharp
CreateBill(order)
    .TapIf(bill => bill.Total > CreditLimit, _approvals.Request);
```

### `TapIfElse`

```csharp
Result<T> TapIfElse(Func<T, bool> condition, Func<T, Result> ifTrue, Func<T, Result> ifFalse)
```

Runs one of two may-fail side effects, depending on the condition. Exactly one runs; when it fails,
the chain fails with its failures.

```csharp
CreateBill(order)
    .TapIfElse(
        bill => bill.Customer.WantsPaper,
        _printer.Print,
        _mailer.Send);
```

### `TapIfOfType`

```csharp
Result<T> TapIfOfType<TTarget>(Func<TTarget, Result> sideEffect)   // where TTarget : T
```

Runs the may-fail side effect only when the value is a `TTarget`, and hands it over already
narrowed. A value of another type, or `null`, is skipped as if the side effect had succeeded.

```csharp
GetPayment(id)
    .TapIfOfType<CardPayment>(card => _fraudCheck.Verify(card));
```

## Failure handling

### `IfFailed`

```csharp
Result<T> IfFailed(Action<IReadOnlyList<Failure>> sideEffect)
Result    IfFailed(Action<IReadOnlyList<Failure>> sideEffect)     // on Result
```

The mirror of [`Do`](#do): runs only on the **failure** track, receives every failure, and forwards
the result unchanged. A successful result passes straight through. The side effect returns nothing,
so it cannot swallow or rescue a failure: the result stays red. Use it to log or report at the end of
a chain.

```csharp
await Process(command)
    .IfFailed(failures => _log.Warn(failures[0].ToString()));
```

## Leaving the rails

### `Match`

```csharp
TOut Match<TOut>(Func<T, TOut> onSuccess, Func<IReadOnlyList<Failure>, TOut> onFailure)
TOut Match<TOut>(Func<TOut> onSuccess, Func<IReadOnlyList<Failure>, TOut> onFailure)   // on Result
```

Leaves the rails: exactly one branch runs and its return value is the result. `onSuccess` gets the
value (or nothing, for a non-generic `Result`); `onFailure` gets every failure. Both branches may be
asynchronous, which makes the whole `Match` return a `Task<TOut>`.

`Match` belongs at the boundary of the application, such as a controller, a message consumer or
the top of a handler. Everything before it stays inside the extensions and never touches the value
directly.

```csharp
string message = await SendBill(customerId)
    .Match(
        onSuccess: number => $"Sent bill {number}",
        onFailure: failures => $"Could not send the bill: {failures[0].Title}");
```

## Entering the rails

### `Result.Try`

```csharp
static Result    Result.Try(Action action, Func<Exception, Failure> onException)
static Result<T> Result.Try<T>(Func<T> function, Func<Exception, Failure> onException)
```

A static extension on `Result` that brings code which throws onto the rails. It runs the delegate
and, when it throws, turns the exception into a failure through `onException`. Asynchronous
overloads take a `Func<Task>` / `Func<Task<T>>` and await it.

An `OperationCanceledException` is **not** caught: it propagates, so cancellation keeps working
as usual.

```csharp
Result<Config> config = Result.Try(
    () => JsonSerializer.Deserialize<Config>(json)!,
    exception => FailureBuilder
        .For(Failures.InvalidConfig, "The configuration could not be read")
        .WithException(exception)
        .BuildFailure());
```
