using Ogu.Response;

using System.Net;

namespace Unit.Tests.Response;

public class ValidationFailureExtensionsTests
{
    [Fact]
    public void ToResponseOfPreservesAttemptedValue()
    {
        var failure = new ValidationFailure("Quantity", "Quantity is out of range", 0);
        var single = failure.ToResponseOf<int>();
        var multiple = new[] { failure }.ToResponseOf<int>();

        Assert.Equal(HttpStatusCode.BadRequest, single.Status);
        Assert.Same(failure, Assert.Single(Assert.Single(single.Errors).ValidationFailures));
        Assert.Same(failure, Assert.Single(Assert.Single(multiple.Errors).ValidationFailures));
    }

    [Fact]
    public void ToResponse_WithValidationFailure_ReturnsResponse()
    {
        var validationFailure = new ValidationFailure("TestProperty", "Test error message");

        // Act
        var response = ValidationFailureExtensions.ToResponse(validationFailure);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.Status);
        Assert.Single(response.Errors);

        var failure = response.Errors.First().ValidationFailures.First();

        Assert.Equal(validationFailure, failure);
    }

    [Fact]
    public void ToResponse_WithValidationFailureList_ReturnsResponse()
    {
        List<ValidationFailure> validationFailures =
        [
            new ValidationFailure("TestProperty1", "Test error message 1"),
            new ValidationFailure("TestProperty2", "Test error message 2")
        ];

        // Act
        var response = ValidationFailureExtensions.ToResponse(validationFailures);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.Status);
        Assert.Single(response.Errors);

        var failures = response.Errors.First().ValidationFailures;

        Assert.Equal(validationFailures, failures);
        Assert.Equal(2, failures.Count);
    }

    [Fact]
    public void ToResponseT_WithValidationFailure_ReturnsResponse()
    {
        var validationFailure = new ValidationFailure("TestProperty", "Test error message");

        // Act
        var response = ValidationFailureExtensions.ToResponse<int>(validationFailure);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.Status);
        Assert.Single(response.Errors);

        var failure = response.Errors.First().ValidationFailures.First();

        Assert.Equal(validationFailure, failure);
    }

    [Fact]
    public void ToResponseT_WithValidationFailureList_ReturnsResponse()
    {
        List<ValidationFailure> validationFailures =
        [
            new ValidationFailure("TestProperty1", "Test error message 1"),
            new ValidationFailure("TestProperty2", "Test error message 2")
        ];

        // Act
        var response = ValidationFailureExtensions.ToResponse<int>(validationFailures);

        // Assert
        Assert.NotNull(response);
        Assert.False(response.Success);
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.Status);
        Assert.Single(response.Errors);

        var failures = response.Errors.First().ValidationFailures;

        Assert.Equal(validationFailures, failures);
        Assert.Equal(2, failures.Count);
    }
}