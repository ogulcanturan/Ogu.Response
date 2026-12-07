# Ogu.AspNetCore.Response

Converts Ogu.Response envelopes and ASP.NET Core model-state errors to MVC `IActionResult`. Ogu.Response is included as a dependency.

```bash
dotnet add package Ogu.AspNetCore.Response
```

Import `Ogu.Response` to use `ToAction()` in controllers. It applies the response's HTTP status and emits a status-only result for 204, 205, and 304 by default.

```csharp
using System.Net;
using Ogu.Response;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        HttpStatusCode.OK.ToSuccessResponseOf(new { available = true }).ToAction();
}
```

For controllers using `[ApiController]`, configure `InvalidModelStateResponseFactory` when automatic model-state validation is enabled. Use `ModelState.ToResponse<T>()` when you need to enrich a concrete failure response before returning it.

```csharp
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context => context.ModelState.ToAction();
});
```

Use `ExecuteResultAsync(HttpContext)` to write the action result from an exception handler, and select `ExceptionTraceLevel.None` for public responses to unexpected errors.

[ASP.NET Core usage and exception handling](https://github.com/ogulcanturan/Ogu.Response#aspnet-core) · [Sample API](https://github.com/ogulcanturan/Ogu.Response/tree/master/samples/Sample.Api)
