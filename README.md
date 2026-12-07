# <img src="logo/ogu-logo.png" alt="Header" width="24"/> Ogu.Response

[![.NET Core Desktop](https://github.com/ogulcanturan/Ogu.Response/actions/workflows/dotnet.yml/badge.svg?branch=master)](https://github.com/ogulcanturan/Ogu.Response/actions/workflows/dotnet.yml)
[![NuGet](https://img.shields.io/nuget/v/Ogu.Response.Abstractions.svg?color=1ecf18)](https://nuget.org/packages/Ogu.Response.Abstractions)
[![Nuget](https://img.shields.io/nuget/dt/Ogu.Response.Abstractions.svg?logo=nuget)](https://nuget.org/packages/Ogu.Response.Abstractions)


Ogu.Response provides a response envelope for .NET APIs. It carries a typed payload, an operation outcome, an HTTP status, structured errors, and optional metadata. Keep application method signatures as `IResponse` or `IResponse<T>` and deserialize JSON into `Response<T>`.

## Installation

| Package | Use it for |
| --- | --- |
| [Ogu.Response](https://www.nuget.org/packages/Ogu.Response) | Constructing responses and using built-in validation rules. It includes the abstractions as a dependency. |
| [Ogu.AspNetCore.Response](https://www.nuget.org/packages/Ogu.AspNetCore.Response) | Returning responses from MVC controllers and mapping model-state errors. It includes Ogu.Response as a dependency. |
| [Ogu.Response.Abstractions](https://www.nuget.org/packages/Ogu.Response.Abstractions) | Referencing response and validation contracts, `Error`, and `ValidationFailure` from a contracts project. |

Install the package that matches the project. For an ASP.NET Core MVC application, install `Ogu.AspNetCore.Response`. For a client that reads `Response<T>`, install `Ogu.Response`.

```bash
dotnet add package Ogu.AspNetCore.Response
```

The examples describe the API in this repository. Use matching versions of the Ogu.Response packages when referencing more than one directly.

## Creating and returning responses

```csharp
using System.Net;
using Ogu.Response;
using Ogu.Response.Abstractions;

var success = Response.Ok(new[] { "Freezing", "Bracing", "Chilly" });
var failure = Response.Fail<string[]>(HttpStatusCode.BadRequest, Error.Create("Invalid request"));
var noContent = Response.Empty(HttpStatusCode.NoContent);

IResponse acknowledged = HttpStatusCode.OK.ToSuccessResponse();
IResponse<string[]> typed = HttpStatusCode.OK.ToSuccessResponseOf(success.Data);
IResponse missing = HttpStatusCode.NotFound.ToFailureResponse("Forecast not found");
IResponse<string[]> rejected = HttpStatusCode.BadRequest.ToFailureResponseOf<string[]>("Invalid request");
```

- Return `IResponse<T>` when callers know the payload type. It keeps access to `Data` typed, including for value types. Use `IResponse` when the caller only needs the outcome and diagnostics or when payload types vary. Returning a `Response<T>` through either interface reuses the same response instance. Reading a value-type payload through the untyped `Data` property boxes the value.
- Use `Response.Ok`, `Response.Empty`, or `Response.Fail` to construct a concrete response. The HTTP-status extensions are convenient when returning an interface. The full constructor accepts `data`, `success`, `status`, then optional `extras` and `errors`. Use named arguments for the collections.
- Check `Success` before using `Data`. `Success` records the application outcome independently of the HTTP status. Failure factories use `default(T)` for the payload.
- Use `ToFailureOf<T>()` to forward a known failure as a different payload type. It preserves status, errors, and metadata and supplies a default payload. Use `ToResponseOf<T>()` when you intend to retain or convert the original payload.

```csharp
if (!settlement.Success)
{
    return settlement.ToFailureOf<OrderReceipt>();
}
```

### Adding metadata

Set extras while you own the concrete response, before returning it as an interface or handing it to a serializer.

```csharp
IResponse response = Response.Fail<OrderReceipt>(
        HttpStatusCode.Conflict,
        Error.Create("The order was changed by another request."))
    .SetExtra("concurrencyConflicts", conflicts)
    .SetExtra("requestId", requestId);
```

| What you have | API | What it does |
| --- | --- | --- |
| Individual entries | `response.SetExtra(key, value)` | Adds or replaces an entry on the same response. The first write allocates its dictionary. Later writes reuse it, with occasional growth as new keys are added. |
| A collection of entries | `response.SetExtras(extras)` | Merges the entries into the same response and replaces matching keys. It reserves capacity for the batch when initializing the dictionary. A `null` or empty argument does nothing. |
| A shared response that needs request-specific metadata | `response.WithExtra(key, value)` | Creates a new response with a separate metadata dictionary. It copies entries by reference, and the payload and errors are shared. |

Responses that carry no extras return a shared empty dictionary. Reading `Extras` does not allocate a dictionary per response. Pass an existing batch to `SetExtras`, or call `SetExtra` as each value becomes available. Chaining `WithExtra` for a batch copies the accumulated entries each time.

`Extras` is a read-only view. Read the property after updating the response to get the current view, since a previously retrieved shared empty dictionary stays empty. Complete edits before sharing or caching the response. For HTTP-only metadata such as a correlation ID, use a header when clients do not need the value in the envelope.

## Errors and validation

Use `Error.Create(description)` for a simple application error and `new Error(title, description, code: "...")` when clients need a stable machine-readable code. Client branching should use codes so that messages can be edited or localized independently. Use `Error.Validation(failure)` or `Error.Validation(failures)` to group field failures under one error. Pass a single `Error` directly to `Response.Fail` when you have one.

Build validation failures on a request-local `Validated` instance with `AddFailure`. Its backing list is allocated only when there are failures, and `Failures` is exposed read-only. When you build the error or response from a caller-owned list, the library snapshots the collection. Empty error and validation-failure collections are shared.

```csharp
if (quantity <= 0)
{
    validated.AddFailure(new ValidationFailure(
        propertyName: "Quantity",
        message: "Quantity must be greater than zero.",
        attemptedValue: quantity,
        code: "quantity.out_of_range"));
}

if (validated.HasFailed)
{
    return validated.Failures.ToResponse<OrderReceipt>();
}
```

`ToResponse<T>()` on a validation failure or list of failures creates a concrete HTTP 400 response. Use `ToResponse()` when there is no typed payload. `AttemptedValue` preserves the supplied input separately from the message. For sensitive fields, keep both the attempted value and any literal input out of the public response.

### Built-in validation rules

| Rules | What they check |
| --- | --- |
| `NotNullRule`, `NotEmptyRule` | Required values. The string overload of `NotEmptyRule` also rejects whitespace. |
| `GreaterThanRule`, `SmallerThanRule`, `EqualToRule` | Numeric comparisons. Overloads accepting text can store a parsed number. |
| `ValidBooleanRule`, `ValidEnumRule`, `ValidNumberRule` | Boolean, enum, or numeric input. |
| `ValidHashSetRule<T>` | Delimited input parsed into a set. Overloads accept separators, a comparer, and parsing options. |
| `ValidJsonRule` | JSON text on .NET Core 3.1 and later .NET targets. Dispose the stored `JsonDocument` when done. |

After a parsing rule succeeds, obtain its parsed value with `GetStoredValue<T>()` to avoid parsing the input twice.

```csharp
var idsRule = ValidationRules.ValidHashSetRule<int>(nameof(request.Ids), request.Ids);

if (idsRule.IsFailed())
{
    return idsRule.Failure.ToResponse<HashSet<int>>();
}

return Response.Ok(idsRule.GetStoredValue<HashSet<int>>());
```

| Evaluation method | When to use it |
| --- | --- |
| `ValidateFirstOrDefault()` | Stop at the first failure among synchronous rules. |
| `ValidateAll()` | Collect all failures from synchronous rules. |
| `ValidateFirstOrDefaultAsync(cancellationToken)` | Evaluate synchronous and asynchronous rules in order and stop at the first failure. |
| `ValidateAllAsync(cancellationToken)` | Collect failures from independent rules that can run concurrently. |

Run cheap checks before I/O. Evaluate dependent rules in order, and avoid using `ValidateAllAsync` when rules share a resource such as the same EF Core `DbContext`.

### Custom rules and validators

Use a failure factory to create or localize the message when it is needed. A rule condition returns `true` when validation passes. Use `store.Store(value)` to keep a parsed value that callers will need after a successful rule.

```csharp
var rule = new ValidationRule(
    createFailure: () => new ValidationFailure(
        nameof(request.Sku),
        localizer["Validation.SkuAlreadyExists"],
        code: "sku.already_exists"),
    condition: async (_, ct) => !await productRepository.ExistsAsync(request.Sku, ct));

if (await rule.IsFailedAsync(cancellationToken))
{
    validated.AddFailure(rule.Failure);
}
```

Implement `IValidator<TInput, TValidated>` when input validation should return a separate model with parsed values and failures. Extend `Validated` for the failure-collection behavior. Register the dispatcher with `services.AddValidator()` and register each typed validator in DI.

```csharp
builder.Services.AddValidator();
builder.Services.AddSingleton<
    IValidator<GetExamplesSixteenRequest, ValidatedGetExamplesSixteenRequest>,
    GetExamplesSixteenRequestValidator>();
```

Inject `IValidator` to dispatch to a registered validator. Once validation succeeds, use the parsed values on the validated model.

```csharp
var validated = await validator.ValidateAsync<GetExamplesSixteenRequest, ValidatedGetExamplesSixteenRequest>(
    request, cancellationToken);

return validated.HasFailed
    ? validated.Failures.ToResponse<HashSet<int>>()
    : Response.Ok(validated.ParsedIds);
```

The dispatcher is a singleton and `ValidateAsync` resolves validators from the root provider. For a validator that needs a scoped dependency, register the typed validator as scoped and call `ValidateScopedAsync<TInput, TValidated>(input, cancellationToken)` to use a new scope. Inject the typed validator into the caller when it should use the existing request scope. [Sample validators](samples/Sample.Api/Validators)

### Enum errors

For a fixed set of service errors, use the attributes in `Ogu.Response.Abstractions` and `DescriptionAttribute` from `System.ComponentModel`. The combined `[Error]` attribute can supply the title, description, traces, and help link. `ToError()` takes its code from the enum's numeric value. Assign explicit enum values when clients rely on those codes.

```csharp
using Ogu.Response.Abstractions;

public enum OrderError
{
    [Error("Order not found", "No order matches the supplied ID.")]
    NotFound = 1001
}
```

```csharp
var error = OrderError.NotFound.ToError();
IResponse response = HttpStatusCode.NotFound.ToFailureResponse(OrderError.NotFound);
```

## ASP.NET Core

Install `Ogu.AspNetCore.Response` and import `Ogu.Response` for `ToAction()`. It applies `response.Status` to the action result. By default, HTTP 204, 205, and 304 produce a status-only result. Use a status that permits a body when clients need the response data, errors, or extras.

```csharp
using ResponseFactory = Ogu.Response.Response;

// Inside a controller action
return ModelState.IsValid
    ? ResponseFactory.Ok(sample).ToAction()
    : ModelState.ToAction<SampleModel>();
```

An alias for the factory avoids a name collision with `ControllerBase.Response`. For controllers using `[ApiController]` with the automatic model-state filter enabled, configure the invalid-model-state response once. `ModelState.ToResponse<T>()` is available when you need the concrete response before returning it, and `ModelState.ToValidationFailures()` gives you the field failures for custom handling.

```csharp
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context => context.ModelState.ToAction();
});
```

### Exception handling

Handle unexpected exceptions at the HTTP boundary and log the original exception on the server. Use `ExceptionTraceLevel.None` for public responses. Model expected errors, such as a missing order, as failures with their intended HTTP status.

```csharp
app.UseExceptionHandler(handler =>
{
    handler.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()!.Error;
        await exception.ToResponse(ExceptionTraceLevel.None)
            .ToAction()
            .ExecuteResultAsync(context);
    });
});
```

| Trace level | Error details |
| --- | --- |
| `None` | A generic description. |
| `Basic` (default) | The exception message. |
| `Summary` | The message, HResult, help link, and chained exception summaries. |
| `Full` | The message, HResult, help link, and `Exception.ToString()` output. |

Use the more detailed levels only where the recipient can see internal diagnostics. When an integration needs an exception, `error.ToException()` constructs one from the error. `response.Errors.ToException()` returns `null` for an empty list, one exception for a single error, or an `AggregateException` for multiple errors.

## Serialization

### JSON

Use `System.Text.Json` to deserialize the envelope into `Response<T>`. Its public constructor binds the response fields, and the nested `Error` and `ValidationFailure` models are concrete. The server can return an interface from application code. [System.Text.Json constructor binding](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability)

```csharp
using System.Net.Http.Json;
using Ogu.Response;

// For an endpoint response that carries the JSON envelope
var response = await httpResponse.Content
    .ReadFromJsonAsync<Response<SampleModel>>(cancellationToken: cancellationToken);

if (response is { Success: false })
{
    var errors = response.Errors;
}
```

- When an endpoint sends the envelope on both success and failure, read it for HTTP errors too. Check the HTTP status and content type before reading. A status-only response has no envelope.
- Use the payload type declared by the endpoint and compatible options for property names and enum encoding on the server and client. With default options, empty `Errors` and `ValidationFailures` are written as `[]`, and empty `Extras` as `{}`. Missing, `null`, or empty collections normalize to shared empty values when reading.
- Non-null values in `Extras` and `ValidationFailure.AttemptedValue` are read as `JsonElement` by default. Check `ValueKind` before extracting a value. Put fields that clients routinely consume into a typed payload or explicitly define their wire representation. [System.Text.Json handling of object properties](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/converters-how-to#deserialize-inferred-types-to-object-properties)

### Protobuf

Keep the `Response<T>` model in application code and map it to a generated Protobuf message at the transport boundary. Define which payload, error, and metadata fields go on the wire and what types they use. Keep existing field numbers stable and reserve deleted field numbers. [Proto3 schema guidance](https://protobuf.dev/programming-guides/proto3/)

The sample endpoint `POST /api/samples/examples/18` accepts a JSON `SampleModel` and returns `application/protobuf` for success and model-state failures. It maps the `isExample` extra to an optional Boolean and the attempted value to optional text, matching ASP.NET Core model state. Define a typed field and mapping for each additional value you want to send.

```csharp
using Sample.Api.Protobuf;

var bytes = await httpResponse.Content.ReadAsByteArrayAsync(cancellationToken);
var response = SampleResponse.Parser.ParseFrom(bytes).ToResponse();
```

[Sample schema](samples/Sample.Api/Protobuf/sample_response.proto) · [C# mappings](samples/Sample.Api/Protobuf/SampleResponseMapping.cs)

## Sample application

The [Sample API](samples/Sample.Api) includes [controller examples](samples/Sample.Api/Controllers/SamplesController.cs) for response factories, model-state failures, async validation, and Protobuf.