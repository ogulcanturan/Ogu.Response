using Google.Protobuf;
using Microsoft.AspNetCore.Mvc;
using Ogu.Response;
using Ogu.Response.Abstractions;
using Sample.Api.Models.Requests;
using Sample.Api.Models.ValidatedRequests;
using Sample.Api.Protobuf;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using ResponseFactory = Ogu.Response.Response;

namespace Sample.Api.Controllers;

[Route("api/[controller]")]
public class SamplesController(IValidator validator) : ControllerBase
{
    private static readonly string[] Samples = new[]
    {
        "Freezing", "Bracing", "Chilly"
    };

    [HttpGet("examples/1")]
    public IActionResult GetExample1()
    {
        var notEmptyRule = ValidationRules.NotEmptyRule(nameof(Samples), Samples);

        if(notEmptyRule.IsFailed())
        {
            return notEmptyRule.Failure.ToResponse().ToAction();
        }

        return ResponseFactory.Ok(Samples).ToAction();
    }

    [HttpGet("examples/2")]
    public IResponse GetExample2()
    {
        return ResponseFactory.Fail(HttpStatusCode.OK, ErrorKind.ExampleErrorOccurred.ToError());
    }

    [HttpGet("examples/3")]
    public IActionResult GetExample3()
    {
        return ResponseFactory.Ok(ErrorKind.ExampleErrorOccurred).ToAction();
    }

    [HttpGet("examples/5")]
    public IActionResult GetExample5()
    {
        return ResponseFactory.Ok(Samples).WithExtra(SampleResponseMapping.IsExampleKey, true).ToAction();
    }

    [HttpGet("examples/6")]
    public IActionResult GetExample6()
    {
        return new ValidationFailure("example6", "value is required").ToResponse().ToAction();
    }

    [HttpGet("examples/8")]
    public IActionResult GetExample8()
    {
        try
        {
            int x = 0;
            int y = 5 / x; // Will throw an exception

            return ResponseFactory.Empty().ToAction();
        }
        catch (Exception ex)
        {
            return ex.ToResponse().ToAction();
        }
    }

    [HttpGet("examples/9")]
    public IActionResult GetExample9()
    {
        return ResponseFactory.Fail(HttpStatusCode.OK, Error.Create("Something went wrong...")).ToAction();
    }

    [HttpPost("examples/10")]
    public IActionResult GetExample10([FromBody] SampleModel sample)
    {
        return ModelState.IsValid
            ? ResponseFactory.Empty().ToAction()
            : ModelState.ToAction();
    }

    [HttpPost("examples/11")]
    public IActionResult GetExample11()
    {
        return ResponseFactory.Fail(HttpStatusCode.BadRequest).ToAction();
    }

    [HttpGet("examples/12")]
    public IActionResult GetExample12()
    {
        const string json = """
                            {
                              "Success": false,
                              "Status": 400,
                              "Errors": [{
                                "Title": "Validation Error",
                                "Description": "One or more validation errors occurred.",
                                "Type": 1,
                                "ValidationFailures": [{
                                  "PropertyName": "Name",
                                  "Message": "Name is required."
                                }]
                              }]
                            }
                            """;

        var response = JsonSerializer.Deserialize<Response<SampleModel>>(json);
        return response.ToAction();
    }

    [HttpPost("examples/13")]
    public IActionResult GetExamples13([FromBody] string id)
    {
        var idRule = ValidationRules.GreaterThanRule(nameof(id), id, 0);
        
        if (idRule.IsFailed())
        {
            return idRule.Failure.ToResponse().ToAction();
        }

        var storedIdValue = idRule.GetStoredValue<int>();

        return ResponseFactory.Ok(storedIdValue).ToAction();
    }

    [HttpGet("examples/14")]
    public IActionResult GetExamples14([FromQuery][Required] ExceptionTraceLevel traceLevel)
    {
        try
        {
            var innerInnerEx = new InvalidOperationException("Operation isn't valid");

            var innerEx = new ApplicationException("Application caught an expected exception", innerInnerEx);

            throw new ExternalException("There are some exceptions", innerEx);
        }
        catch (Exception ex)
        {
            return ex.ToResponse(traceLevel).ToAction();
        }
    }

    [HttpGet("examples/15")]
    public IActionResult GetExamples15()
    {
        var innerInnerEx = new InvalidOperationException("Operation isn't valid");
        var innerEx = new ApplicationException("Application caught an expected exception", innerInnerEx);
        throw new Exception("There are some exceptions", innerEx);
    }

    [HttpGet("examples/16")]
    public async Task<IActionResult> GetExamples16(GetExamplesSixteenRequest request)
    {
        var validated = await validator.ValidateAsync<GetExamplesSixteenRequest, ValidatedGetExamplesSixteenRequest>(request);

        return validated.HasFailed ? validated.Failures.ToResponse().ToAction() : ResponseFactory.Ok(validated.ParsedIds).ToAction();
    }

    /// <summary>
    /// Advanced example: Async validation with sync-first-then-async pattern.
    /// Demonstrates conditional rules, parsed value extraction, and async database checks.
    /// </summary>
    [HttpPost("examples/17")]
    public async Task<IActionResult> GetExamples17([FromBody] CreateProductRequest request)
    {
        var validated = await validator.ValidateAsync<CreateProductRequest, ValidatedCreateProductRequest>(request);

        return validated.HasFailed
            ? validated.Failures.ToResponse().ToAction()
            : ResponseFactory.Ok(new
            {
                validated.Name,
                Price = validated.ParsedPrice,
                Category = validated.ParsedCategory.ToString(),
                validated.Sku
            }, HttpStatusCode.Created).ToAction();
    }

    [HttpPost("examples/18")]
    [Produces("application/protobuf")]
    public IActionResult GetExample18([FromBody] SampleModel sample)
    {
        var response = ModelState.IsValid
            ? ResponseFactory.Ok(sample)
            : ModelState.ToResponse<SampleModel>();

        Response.StatusCode = (int)response.Status;
        return File(response.WithExtra(SampleResponseMapping.IsExampleKey, true).ToProtobuf().ToByteArray(),
            "application/protobuf");
    }
}
