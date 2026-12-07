using Ogu.Response;
using Ogu.Response.Abstractions;
using System;
using System.Linq;
using System.Net;
using System.Text.Json;

namespace Sample.Api.Protobuf;

public static class SampleResponseMapping
{
    internal const string IsExampleKey = "isExample";

    public static SampleResponse ToProtobuf(this Response<SampleModel> response)
    {
        var message = new SampleResponse
        {
            Success = response.Success,
            Status = (int)response.Status
        };

        if (response.Data is { } data)
        {
            message.Data = new SampleData { Id = data.Id, Age = data.Age };
            if (data.Name != null) message.Data.Name = data.Name;
        }

        message.Errors.AddRange(response.Errors.Select(ToProtobuf));
        if (response.Extras.TryGetValue(IsExampleKey, out var isExample))
        {
            message.IsExample = isExample switch
            {
                bool value => value,
                JsonElement { ValueKind: JsonValueKind.True or JsonValueKind.False } element => element.GetBoolean(),
                _ => throw new ArgumentException("The sample Protobuf field 'is_example' expects a boolean.", nameof(response))
            };
        }

        return message;
    }

    public static Response<SampleModel> ToResponse(this SampleResponse message)
    {
        var data = message.Data is { } payload
            ? new SampleModel { Id = payload.Id, Name = payload.HasName ? payload.Name : null, Age = payload.Age }
            : null;

        var response = new Response<SampleModel>(data, message.Success, (HttpStatusCode)message.Status,
            errors: message.Errors.Select(ToError).ToArray());
        return message.HasIsExample ? response.WithExtra(IsExampleKey, message.IsExample) : response;
    }

    private static ResponseError ToProtobuf(Error error)
    {
        var message = new ResponseError { Type = (ResponseErrorKind)error.Type };
        if (error.Title != null) message.Title = error.Title;
        if (error.Description != null) message.Description = error.Description;
        if (error.Traces != null) message.Traces = error.Traces;
        if (error.Code != null) message.Code = error.Code;
        if (error.HelpLink != null) message.HelpLink = error.HelpLink;

        message.ValidationFailures.AddRange(error.ValidationFailures.Select(ToProtobuf));
        return message;
    }

    private static FieldFailure ToProtobuf(ValidationFailure failure)
    {
        var message = new FieldFailure { Severity = (FailureSeverity)failure.Severity };
        if (failure.PropertyName != null) message.PropertyName = failure.PropertyName;
        if (failure.Message != null) message.Message = failure.Message;
        if (failure.Code != null) message.Code = failure.Code;
        if (failure.AttemptedValue != null)
        {
            message.AttemptedValue = failure.AttemptedValue switch
            {
                string text => text,
                JsonElement { ValueKind: JsonValueKind.String } element => element.GetString(),
                _ => throw new ArgumentException("The sample Protobuf schema expects a text attempted value.", nameof(failure))
            };
        }

        return message;
    }

    private static Error ToError(ResponseError message)
    {
        return new Error(message.HasTitle ? message.Title : null,
            message.HasDescription ? message.Description : null,
            message.HasTraces ? message.Traces : null,
            message.HasCode ? message.Code : null,
            message.HasHelpLink ? message.HelpLink : null,
            message.ValidationFailures.Select(failure => new ValidationFailure(
                failure.HasPropertyName ? failure.PropertyName : null,
                failure.HasMessage ? failure.Message : null,
                failure.HasAttemptedValue ? failure.AttemptedValue : null,
                (Severity)failure.Severity,
                failure.HasCode ? failure.Code : null)).ToArray(),
            (ErrorType)message.Type);
    }
}
