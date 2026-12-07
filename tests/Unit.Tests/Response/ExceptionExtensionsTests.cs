using Ogu.Response;
using Ogu.Response.Abstractions;
using System.Net;

namespace Unit.Tests.Response;

public class ExceptionExtensionsTests
{
    [Theory]
    [InlineData(ExceptionTraceLevel.None)]
    [InlineData(ExceptionTraceLevel.Basic)]
    [InlineData(ExceptionTraceLevel.Summary)]
    [InlineData(ExceptionTraceLevel.Full)]
    public void ToResponsePreservesRequestedExceptionDetails(ExceptionTraceLevel level)
    {
        var exception = new InvalidOperationException("outer", new ArgumentException("inner")) { HelpLink = "/help" };

        var response = exception.ToResponse<int>(level);

        Assert.False(response.Success);
        Assert.Equal(HttpStatusCode.InternalServerError, response.Status);
        Assert.Equal(0, response.Data);
        var error = Assert.Single(response.Errors);
        Assert.Equal(ErrorType.Exception, error.Type);
        Assert.Equal(level == ExceptionTraceLevel.None
            ? ResponseDefaults.ErrorDescriptions.SomethingWentWrong : "outer", error.Description);

        switch (level)
        {
            case ExceptionTraceLevel.Summary:
                Assert.Equal("InvalidOperationException: outer -> ArgumentException: inner", error.Traces);
                break;
            case ExceptionTraceLevel.Full:
                Assert.Equal(exception.ToString(), error.Traces);
                break;
            default:
                Assert.Null(error.Traces);
                break;
        }

        var includesMetadata = level is ExceptionTraceLevel.Summary or ExceptionTraceLevel.Full;
        Assert.Equal(includesMetadata ? exception.HResult.ToString() : null, error.Code);
        Assert.Equal(includesMetadata ? exception.HelpLink : null, error.HelpLink);
    }

    [Fact]
    public void ToResponsePreservesExceptionOrder()
    {
        var response = new Exception[]
        {
            new InvalidOperationException("first"),
            new AggregateException(new ArgumentException("second"), new FormatException("third"))
        }.ToResponse();

        Assert.False(response.Success);
        Assert.Equal(HttpStatusCode.InternalServerError, response.Status);
        Assert.Equal(new[] { "first", "second", "third" }, response.Errors.Select(error => error.Description));
    }

    [Fact]
    public void StatusExtensionsKeepLegacyAggregateExceptionBehavior()
    {
        var aggregate = new AggregateException(new ArgumentException("first"), new FormatException("second"));
        var status = HttpStatusCode.BadGateway;

        var untyped = status.ToFailureResponse(aggregate);
        var typed = status.ToFailureResponseOf<int>(aggregate);

        Assert.Equal(status, untyped.Status);
        Assert.Equal(new[] { "first", "second" }, untyped.Errors.Select(error => error.Description));
        Assert.Equal(status, typed.Status);
        Assert.Equal(aggregate.Message, Assert.Single(typed.Errors).Description);
        Assert.Equal(aggregate.Message, Assert.Single(aggregate.ToResponseOf<int>().Errors).Description);
    }
}
