using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Ogu.Response;
using Ogu.Response.Abstractions;
using System.Net;
using ResponseFactory = Ogu.Response.Response;

namespace Unit.Tests.AspNetCore.Response;

public class ExtensionsTests
{
    [Theory]
    [InlineData(HttpStatusCode.NoContent)]
    [InlineData(HttpStatusCode.ResetContent)]
    [InlineData(HttpStatusCode.NotModified)]
    public void ToActionSuppressesBodyForBodylessStatus(HttpStatusCode status)
    {
        IResponse response = ResponseFactory.Empty(status);
        var result = Assert.IsType<StatusCodeResult>(response.ToAction());

        Assert.Equal((int)status, result.StatusCode);
    }

    [Fact]
    public void ToActionUsesUntypedResponsesStatusAndPreservesConcreteBody()
    {
        IResponse response = ResponseFactory.Ok("product", HttpStatusCode.Created);

        var result = Assert.IsType<ObjectResult>(response.ToAction());

        Assert.Equal(201, result.StatusCode);
        Assert.Same(response, result.Value);
    }

    [Fact]
    public void ToSuccessResponseOfPassesAnonymousPayloadAndStatusToAction()
    {
        var payload = new { available = true };

        var result = Assert.IsType<ObjectResult>(HttpStatusCode.Created.ToSuccessResponseOf(payload).ToAction());
        var response = Assert.IsAssignableFrom<IResponse>(result.Value);

        Assert.Equal(201, result.StatusCode);
        Assert.True(response.Success);
        Assert.Same(payload, response.Data);
    }

    [Fact]
    public void ToActionIncludesConcreteValidationResponse()
    {
        var modelState = new ModelStateDictionary();
        modelState.SetModelValue("Name", "Jo", "Jo");
        modelState.AddModelError("Name", "Name is required");

        var result = Assert.IsType<ObjectResult>(modelState.ToAction<string>());
        var response = Assert.IsType<Response<string>>(result.Value);

        Assert.Equal(400, result.StatusCode);
        Assert.False(response.Success);
        var failure = Assert.Single(Assert.Single(response.Errors).ValidationFailures);
        Assert.Equal("Name", failure.PropertyName);
        Assert.Equal("Jo", failure.AttemptedValue);
    }

    [Fact]
    public void LegacyModelStateExtensionsSupportCustomStatusAndTypedResponse()
    {
        var modelState = new ModelStateDictionary();
        modelState.AddModelError("Name", "Name is required");

        var status = HttpStatusCode.UnprocessableEntity;
        var result = Assert.IsType<ObjectResult>(status.ToFailureResponseOf<int>(modelState).ToAction());
        var response = Assert.IsType<Response<int>>(result.Value);

        Assert.Equal((int)status, result.StatusCode);
        Assert.Equal(status, response.Status);
        Assert.Equal(0, response.Data);
        Assert.Equal(status, status.ToFailureResponse(modelState).Status);
        Assert.Equal(HttpStatusCode.BadRequest, modelState.ToResponseOf<int>().Status);
    }
}