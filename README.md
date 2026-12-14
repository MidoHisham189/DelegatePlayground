# C# Delegates Playground

A .NET 9 class library demonstrating C# delegate fundamentals—from basic single-cast delegates and multicast invocation lists to custom generic delegates and decoupled data processing pipelines.

## Project Structure
All implementations reside in **`DelegatePlayground.Lib`** (`net9.0`):

* **`SimpleDelegate.cs`** – Basic delegate declarations, method-group assignments, and single-target invocation.
* **`MultiCastDelegate.cs`** – Combining multiple methods into a single delegate invocation list using `+=` and `-=`.
* **`GenericDelegate.cs`** – Defining type-safe generic delegate signatures (`<T>`, `<T, TResult>`) without relying on built-in `Func`, `Action`, or `Predicate` wrappers.
* **`DelegateExample.cs`** – A generic data processing pipeline (`ProcessOrder<TSource, TResult>`) that decouples collection iteration from runtime filtering, transformation, and logging rules.

## Pipeline Example (`DelegateExample.cs`)
```csharp
var pipeline = new DelegateExample();

var results = pipeline.ProcessOrder(
    orders,
    o => o.IsPaid && o.Amount > 100m,
    o => $"Order #{o.Id}: ${o.Amount:F2}",
    summary => Console.WriteLine(summary)
);
