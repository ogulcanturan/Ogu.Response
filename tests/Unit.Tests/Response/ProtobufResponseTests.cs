using Google.Protobuf;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ogu.Response;
using Ogu.Response.Abstractions;
using Sample.Api;
using Sample.Api.Controllers;
using Sample.Api.Protobuf;
using System.Net;
using ResponseFactory = Ogu.Response.Response;

namespace Unit.Tests.Response;

public class ProtobufResponseTests
{
    [Fact]
    public void RoundTripPreservesTypedSuccess()
    {
        var input = new SampleModel { Id = 0, Name = "Example", Age = 28 };

        var output = RoundTrip(ResponseFactory.Ok(input, HttpStatusCode.Created));

        Assert.True(output.Success);
        Assert.Equal(HttpStatusCode.Created, output.Status);
        Assert.Empty(output.Errors);
        Assert.Empty(output.Extras);
        Assert.NotNull(output.Data);
        Assert.Equal(input.Id, output.Data.Id);
        Assert.Equal(input.Name, output.Data.Name);
        Assert.Equal(input.Age, output.Data.Age);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RoundTripPreservesIsExampleExtra(bool isExample)
    {
        var response = ResponseFactory.Ok(new SampleModel()).WithExtra("isExample", isExample);

        var output = RoundTrip(response);

        Assert.Equal(isExample, Assert.IsType<bool>(output.Extras["isExample"]));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Jo")]
    public void RoundTripPreservesNestedErrorsAndOptionalFields(string? attemptedValue)
    {
        var failure = new ValidationFailure("Name", "Name is required", attemptedValue, Severity.Warning, "required");
        var error = new Error("Invalid input", "Check the name", code: "", validationFailures: [failure],
            type: ErrorType.Validation);

        var output = RoundTrip(ResponseFactory.Fail<SampleModel>(HttpStatusCode.BadRequest, error));

        Assert.False(output.Success);
        Assert.Equal(HttpStatusCode.BadRequest, output.Status);
        Assert.Null(output.Data);
        var parsedError = Assert.Single(output.Errors);
        Assert.Equal(error.Title, parsedError.Title);
        Assert.Equal(error.Description, parsedError.Description);
        Assert.Equal("", parsedError.Code);
        Assert.Null(parsedError.HelpLink);
        Assert.Null(parsedError.Traces);
        Assert.Equal(ErrorType.Validation, parsedError.Type);
        var parsedFailure = Assert.Single(parsedError.ValidationFailures);
        Assert.Equal(failure.PropertyName, parsedFailure.PropertyName);
        Assert.Equal(failure.Message, parsedFailure.Message);
        Assert.Equal(attemptedValue, parsedFailure.AttemptedValue);
        Assert.Equal(failure.Severity, parsedFailure.Severity);
        Assert.Equal(failure.Code, parsedFailure.Code);
    }

    [Fact]
    public void SampleEndpointReturnsProtobufValidationFailure()
    {
        var controller = new SamplesController(null!)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        controller.ModelState.SetModelValue("Name", "Jo", "Jo");
        controller.ModelState.AddModelError("Name", "Name is too short");

        var result = Assert.IsType<FileContentResult>(controller.GetExample18(new SampleModel()));
        var response = SampleResponse.Parser.ParseFrom(result.FileContents).ToResponse();

        Assert.Equal("application/protobuf", result.ContentType);
        Assert.Equal(400, controller.Response.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response.Status);
        Assert.True(Assert.IsType<bool>(response.Extras["isExample"]));
        var failure = Assert.Single(Assert.Single(response.Errors).ValidationFailures);
        Assert.Equal("Name", failure.PropertyName);
        Assert.Equal("Jo", failure.AttemptedValue);
    }

    private static Response<SampleModel> RoundTrip(Response<SampleModel> response)
    {
        return SampleResponse.Parser.ParseFrom(response.ToProtobuf().ToByteArray()).ToResponse();
    }
}