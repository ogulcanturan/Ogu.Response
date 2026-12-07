# Ogu.Response.Abstractions

Provides `IResponse`, `IResponse<T>`, validation contracts, and the concrete `Error` and `ValidationFailure` models. Reference it from projects that declare response or validation contracts. Use [Ogu.Response](https://www.nuget.org/packages/Ogu.Response) in projects that construct or deserialize `Response<T>`.

```bash
dotnet add package Ogu.Response.Abstractions
```

Use the `Ogu.Response.Abstractions` namespace for the interfaces, `Validated`, and `ValidationRule`. Import `Ogu.Response` for `Error` and `ValidationFailure`.

```csharp
using Ogu.Response.Abstractions;

public sealed class ValidatedQuantity : Validated
{
    public int Quantity { get; set; }
}
```

Collect failures using `validated.AddFailure(new ValidationFailure(...))` during validation. `Failures` starts with a shared empty list and exposes a read-only view of the collected failures. Use `Error.Validation(validated.Failures)` to snapshot them when publishing the error. `AttemptedValue` holds the supplied input, so omit sensitive values from errors that reach clients.

[Response contracts](https://github.com/ogulcanturan/Ogu.Response#creating-and-returning-responses) · [Validation rules and validator registration](https://github.com/ogulcanturan/Ogu.Response#errors-and-validation)