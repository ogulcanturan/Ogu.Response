# Ogu.Response

Constructs `Response<T>` envelopes with typed data, an application outcome, an HTTP status, structured errors, and optional metadata. It also provides built-in validation rules and response conversion helpers.

```bash
dotnet add package Ogu.Response
```

```csharp
using System.Net;
using Ogu.Response;
using Ogu.Response.Abstractions;

IResponse<string> success = Response.Ok("Ready").SetExtra("requestId", "req-42");
IResponse<string> failure = HttpStatusCode.Conflict
    .ToFailureResponseOf<string>(Error.Create("The record has changed."));
```

Return `IResponse<T>` when callers need typed data and `IResponse` when payload types vary. JSON clients deserialize into `Response<T>`. A serializer with its own schema, such as Protobuf, can use a transport mapping.

- Use `Response.Fail` with `Error.Create` for a simple error, or `Error.Validation` to group field failures. Use `ToFailureOf<T>()` to forward a failure with a default payload of a different type.
- Use `SetExtra` for individual metadata entries or `SetExtras` to merge a batch before sharing the response. Omitted collections use shared empty instances. `SetExtras(null)` does nothing.
- Use `WithExtra` when the source response is already shared and you need an independent copy of its metadata.
- Install [Ogu.AspNetCore.Response](https://www.nuget.org/packages/Ogu.AspNetCore.Response) for ASP.NET Core controller and model-state integration.

[Creating responses and adding metadata](https://github.com/ogulcanturan/Ogu.Response#creating-and-returning-responses) · [Validation](https://github.com/ogulcanturan/Ogu.Response#errors-and-validation) · [JSON and Protobuf examples](https://github.com/ogulcanturan/Ogu.Response#serialization)
