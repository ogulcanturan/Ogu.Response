using Ogu.Response;
using Ogu.Response.Abstractions;
using System.Net;
using System.Text.Json;

namespace Unit.Tests.Response;

public class ErrorTests
{
    [Fact]
    public void ValidationFactoryRoundTripsInAResponse()
    {
        IEnumerable<ValidationFailure> failures =
        [
            new ValidationFailure("Name", "Name is too short", "Jo"),
            new ValidationFailure("Age", "Age is outside the range", -1)
        ];
        var response = HttpStatusCode.BadRequest.ToFailureResponseOf<string>(Error.Validation([.. failures]));

        var json = JsonSerializer.Serialize(response);
        var parsed = JsonSerializer.Deserialize<Response<string>>(json);

        var error = Assert.Single(parsed!.Errors);
        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.Equal(new[] { "Name", "Age" }, error.ValidationFailures.Select(failure => failure.PropertyName));
        Assert.Equal("Jo", Assert.IsType<JsonElement>(error.ValidationFailures[0].AttemptedValue).GetString());
    }

    [Fact]
    public void ValidationFactoriesKeepReadOnlySnapshots()
    {
        var failure = new ValidationFailure("Name", "Name is required");
        var failures = new List<ValidationFailure> { failure };
        var single = Error.Validation(failure);
        var multiple = Error.Validation(failures);

        failures.Clear();

        Assert.Equal(ErrorType.Validation, single.Type);
        Assert.Same(failure, Assert.Single(single.ValidationFailures));
        Assert.Same(failure, Assert.Single(multiple.ValidationFailures));
        Assert.Throws<NotSupportedException>(() => ((IList<ValidationFailure>)multiple.ValidationFailures).Clear());
    }

    [Fact]
    public void FactoriesAndFullConstructorSetTheirErrorDetails()
    {
        var standard = Error.Create("Missing");
        var custom = new Error("Invalid input", "Try again");
        var exception = Error.FromException(new InvalidOperationException("Failed"), ExceptionTraceLevel.Summary);

        Assert.Equal(ResponseDefaults.ErrorTitles.Error, standard.Title);
        Assert.Equal("Missing", standard.Description);
        Assert.Equal("Invalid input", custom.Title);
        Assert.Equal("Try again", custom.Description);
        Assert.Equal(ErrorType.Exception, exception.Type);
        Assert.Equal("Failed", exception.Description);
        Assert.Equal("InvalidOperationException: Failed", exception.Traces);
        Assert.Empty(exception.ValidationFailures);
    }
}