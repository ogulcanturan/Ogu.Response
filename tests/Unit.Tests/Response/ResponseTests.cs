using Ogu.Response;
using Ogu.Response.Abstractions;
using System.Net;
using System.Text.Json;
using ResponseFactory = Ogu.Response.Response;

namespace Unit.Tests.Response;

public class ResponseTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public void EmptyCollectionsAreSharedAcrossResponses()
    {
        Assert.Same(Array.Empty<Error>(), ResponseFactory.Ok(1).Errors);
        Assert.Same(Array.Empty<Error>(), ResponseFactory.Empty().Errors);
        Assert.Same(Array.Empty<Error>(), ResponseFactory.Fail<int>(HttpStatusCode.BadRequest).Errors);
        Assert.Same(Array.Empty<ValidationFailure>(), Error.Create("Missing input").ValidationFailures);
        var emptyExtras = ResponseFactory.Ok(1).Extras;
        Assert.Empty(emptyExtras);
        Assert.Same(emptyExtras, ResponseFactory.Empty().Extras);
        Assert.Same(emptyExtras, ResponseFactory.Fail<string>(HttpStatusCode.BadRequest).Extras);
    }

    [Fact]
    public void ToSuccessResponseOfWithoutPayloadUsesDefaultValue()
    {
        var response = HttpStatusCode.Accepted.ToSuccessResponseOf<int>();

        Assert.True(response.Success);
        Assert.Equal(HttpStatusCode.Accepted, response.Status);
        Assert.Equal(0, response.Data);
    }

    [Fact]
    public void SetExtraCreatesOneViewAndReusesItForLaterWrites()
    {
        var response = ResponseFactory.Ok(0);
        var empty = response.Extras;

        Assert.Same(response, response.SetExtra("requestId", "initial"));
        var view = response.Extras;
        Assert.Same(response, response.SetExtra("requestId", "updated").SetExtra("source", null!));

        Assert.Empty(empty);
        Assert.Same(view, response.Extras);
        Assert.Equal("updated", view["requestId"]);
        Assert.Null(view["source"]);
        Assert.Throws<NotSupportedException>(() => ((IDictionary<string, object>)view).Clear());
    }

    [Fact]
    public void SetExtrasMergesABatchAndHandlesAnEmptyBatchAndItsOwnView()
    {
        var response = ResponseFactory.Empty();
        var empty = response.Extras;
        var entries = Enumerable.Range(0, 100).ToDictionary(index => $"metadata{index}", index => (object)index);

        Assert.Same(empty, response.SetExtras(null!).SetExtras(empty).Extras);
        Assert.Same(response, response.SetExtras(entries));
        var view = response.Extras;
        entries.Clear();

        response.SetExtras(new Dictionary<string, object> { ["metadata0"] = "updated" });
        response.SetExtras(view);

        Assert.Same(view, response.Extras);
        Assert.Equal(100, view.Count);
        Assert.Equal("updated", view["metadata0"]);
        Assert.Equal(99, view["metadata99"]);
    }

    [Fact]
    public void ToFailureOfSharesOwnedErrorsAndKeepsMetadataIndependent()
    {
        var error = Error.Create("The order changed");
        IResponse original = ResponseFactory.Fail<int>(HttpStatusCode.Conflict, error);
        var withoutExtras = original.ToFailureOf<string>();
        var withExtras = ResponseFactory.Fail<int>(HttpStatusCode.Conflict, error).SetExtra("requestId", "original");

        var forwarded = withExtras.ToFailureOf<string>();
        forwarded.SetExtra("requestId", "forwarded");

        Assert.Same(original.Extras, withoutExtras.Extras);
        Assert.Same(withExtras.Errors, forwarded.Errors);
        Assert.False(forwarded.Success);
        Assert.Equal(HttpStatusCode.Conflict, forwarded.Status);
        Assert.Null(forwarded.Data);
        Assert.Equal("original", withExtras.Extras["requestId"]);
        Assert.Equal("forwarded", forwarded.Extras["requestId"]);
    }

    [Fact]
    public void ToFailureOfCopiesAnExternallyOwnedErrorCollection()
    {
        var error = Error.Create("The order changed");
        var errors = new List<Error> { error };
        IResponse original = new ExternalResponse(errors.AsReadOnly());

        var forwarded = original.ToFailureOf<int>();
        errors.Clear();

        Assert.Same(error, Assert.Single(forwarded.Errors));
    }

    [Fact]
    public void ToResponseOfConvertsDataAndPreservesMetadataAndErrors()
    {
        var error = Error.Create("Invalid product");
        IResponse response = new Response<object>("42", false, HttpStatusCode.BadRequest, errors: [error])
            .WithExtra("requestId", "abc");

        var typed = response.ToResponseOf<int>();

        Assert.IsType<Response<int>>(typed);
        Assert.Equal(42, typed.Data);
        Assert.False(typed.Success);
        Assert.Equal(HttpStatusCode.BadRequest, typed.Status);
        Assert.Same(error, Assert.Single(typed.Errors));
        Assert.Equal("abc", typed.Extras["requestId"]);
        Assert.Same(typed, typed.ToResponse());
        Assert.Same(typed, typed.ToResponseOf<int>());
        Assert.Equal(0, ResponseFactory.Empty().ToResponseOf<int>().Data);
    }

    [Fact]
    public void ConcreteResponseSupportsTypedAndUntypedInterfaces()
    {
        var data = new Payload("Product", 10);
        var response = ResponseFactory.Ok(data);
        IResponse<Payload> typed = response;
        IResponse<object> covariant = typed;
        IResponse untyped = typed;

        Assert.Same(response, untyped);
        Assert.Same(data, typed.Data);
        Assert.Same(data, covariant.Data);
        Assert.Same(data, untyped.Data);
        Assert.True(untyped.Success);
        Assert.Same(response.Errors, untyped.Errors);
    }

    [Fact]
    public void JsonWrittenFromEitherInterfaceCanBeReadAsConcreteResponse()
    {
        IResponse<Payload> typed = ResponseFactory.Ok(new Payload("Product", 10)).WithExtra("isExample", false);
        IResponse untyped = typed;

        var fromTyped = JsonSerializer.Deserialize<Response<Payload>>(JsonSerializer.Serialize(typed, JsonOptions), JsonOptions);
        var fromUntyped = JsonSerializer.Deserialize<Response<Payload>>(JsonSerializer.Serialize(untyped, JsonOptions), JsonOptions);

        Assert.Equal(typed.Data, fromTyped!.Data);
        Assert.Equal(typed.Data, fromUntyped!.Data);
        Assert.False(Assert.IsType<JsonElement>(fromTyped.Extras["isExample"]).GetBoolean());
        Assert.False(Assert.IsType<JsonElement>(fromUntyped.Extras["isExample"]).GetBoolean());
    }

    [Fact]
    public void UntypedFactoryKeepsConcreteValidationErrors()
    {
        IResponse response = ResponseFactory.Fail(HttpStatusCode.BadRequest,
            Error.Validation(new ValidationFailure("Name", "Name is required")));

        var json = JsonSerializer.Serialize(response, JsonOptions);
        var parsed = JsonSerializer.Deserialize<Response<NoData>>(json, JsonOptions);

        Assert.False(parsed!.Success);
        Assert.Equal(HttpStatusCode.BadRequest, parsed.Status);
        Assert.Equal("Name", Assert.Single(Assert.Single(parsed.Errors).ValidationFailures).PropertyName);
    }

    [Fact]
    public void ResponseAndErrorTakeReadOnlySnapshots()
    {
        var failure = new ValidationFailure("Name", "Name is required");
        var failures = new List<ValidationFailure> { failure };
        var error = Error.Validation(failures);
        var errors = new List<Error> { error };
        var response = ResponseFactory.Fail<string>(HttpStatusCode.BadRequest, errors);

        errors.Clear();
        failures.Clear();

        Assert.Same(error, Assert.Single(response.Errors));
        Assert.Same(failure, Assert.Single(error.ValidationFailures));
        Assert.Throws<NotSupportedException>(() => ((IList<Error>)response.Errors).Clear());
        Assert.Throws<NotSupportedException>(() => ((IList<ValidationFailure>)error.ValidationFailures).Clear());
    }

    [Fact]
    public void ExtrasAreCopiedAndWithExtraReturnsAnIndependentResponse()
    {
        var errors = new[] { Error.Create("Invalid product") };
        var extras = new Dictionary<string, object> { ["requestId"] = "original" };
        var original = new Response<int>(0, false, HttpStatusCode.BadRequest, extras, errors);

        var enriched = original.WithExtra("isExample", true).WithExtra("requestId", "updated");
        extras.Clear();

        Assert.Equal("original", original.Extras["requestId"]);
        Assert.False(original.Extras.ContainsKey("isExample"));
        Assert.Equal("updated", enriched.Extras["requestId"]);
        Assert.True(Assert.IsType<bool>(enriched.Extras["isExample"]));
        Assert.False(enriched.Success);
        Assert.Equal(original.Status, enriched.Status);
        Assert.Equal(original.Data, enriched.Data);
        Assert.Same(errors[0], Assert.Single(original.Errors));
        Assert.Same(original.Errors, enriched.Errors);
        Assert.Throws<NotSupportedException>(() => ((IDictionary<string, object>)enriched.Extras).Clear());

        enriched.SetExtra("requestId", "later");
        Assert.Equal("original", original.Extras["requestId"]);
    }

    [Fact]
    public void JsonRoundTripPreservesTypedDataIncludingDefaultValues()
    {
        var payload = new Payload("Product", 10);
        var response = RoundTrip(ResponseFactory.Ok(payload, HttpStatusCode.Created));

        Assert.True(response.Success);
        Assert.Equal(HttpStatusCode.Created, response.Status);
        Assert.Equal(payload, response.Data);
        Assert.Empty(response.Errors);
        Assert.Equal(0, RoundTrip(ResponseFactory.Ok(0)).Data);
        Assert.False(RoundTrip(ResponseFactory.Ok(false)).Data);
    }

    [Fact]
    public void JsonRoundTripPreservesNestedErrorsAndIndependentStatus()
    {
        const long attemptedValue = 9_007_199_254_740_993L;
        var validation = new ValidationFailure("Id", "Out of range", attemptedValue, Severity.Warning, "range");
        var error = new Error("Invalid product", "Check the name", "trace", "input", "/help",
            [validation], ErrorType.Validation);
        var response = RoundTrip(ResponseFactory.Fail<Payload>(HttpStatusCode.OK, error));

        Assert.False(response.Success);
        Assert.Equal(HttpStatusCode.OK, response.Status);
        Assert.Null(response.Data);
        var parsedError = Assert.Single(response.Errors);
        Assert.Equal(error.Title, parsedError.Title);
        Assert.Equal(error.Description, parsedError.Description);
        Assert.Equal(error.Traces, parsedError.Traces);
        Assert.Equal(error.Code, parsedError.Code);
        Assert.Equal(error.HelpLink, parsedError.HelpLink);
        Assert.Equal(error.Type, parsedError.Type);
        var parsedFailure = Assert.Single(parsedError.ValidationFailures);
        Assert.Equal(validation.PropertyName, parsedFailure.PropertyName);
        Assert.Equal(validation.Message, parsedFailure.Message);
        Assert.Equal(attemptedValue, Assert.IsType<JsonElement>(parsedFailure.AttemptedValue).GetInt64());
        Assert.Equal(validation.Severity, parsedFailure.Severity);
        Assert.Equal(validation.Code, parsedFailure.Code);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"errors\":null}")]
    [InlineData("{\"errors\":[]}")]
    public void JsonNormalizesEmptyErrors(string json)
    {
        var response = JsonSerializer.Deserialize<Response<int>>(json, JsonOptions);

        Assert.Same(Array.Empty<Error>(), response!.Errors);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"extras\":null}")]
    [InlineData("{\"extras\":{}}")]
    public void JsonNormalizesEmptyExtras(string json)
    {
        var response = JsonSerializer.Deserialize<Response<int>>(json, JsonOptions);

        Assert.Same(ResponseFactory.Empty().Extras, response!.Extras);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"validationFailures\":null}")]
    [InlineData("{\"validationFailures\":[]}")]
    public void JsonNormalizesEmptyValidationFailures(string json)
    {
        var error = JsonSerializer.Deserialize<Error>(json, JsonOptions);

        Assert.Same(Array.Empty<ValidationFailure>(), error!.ValidationFailures);
    }

    private static Response<T> RoundTrip<T>(Response<T> response)
    {
        return JsonSerializer.Deserialize<Response<T>>(JsonSerializer.SerializeToUtf8Bytes(response, JsonOptions), JsonOptions)!;
    }

    public sealed record Payload(string Name, int Quantity);

    private sealed class ExternalResponse(IReadOnlyList<Error> errors) : IResponse
    {
        public bool Success => false;
        public HttpStatusCode Status => HttpStatusCode.Conflict;
        public object Data => new();
        public IReadOnlyList<Error> Errors { get; } = errors;
        public IReadOnlyDictionary<string, object> Extras => ResponseFactory.Empty().Extras;
    }
}