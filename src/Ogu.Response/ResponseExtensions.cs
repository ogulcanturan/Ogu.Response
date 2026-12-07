using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Net;

namespace Ogu.Response
{
    public static class ResponseExtensions
    {
        public static IResponse ToResponse<TData>(this IResponse<TData> response)
        {
            return response;
        }

        public static IResponse ToSuccessResponse(this HttpStatusCode status)
        {
            return status.ToSuccessResponse(null);
        }

        public static IResponse ToSuccessResponse(this HttpStatusCode status, object data)
        {
            return Response.Ok(data, status);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status)
        {
            return status.ToFailureResponseOf<object>();
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, Error error)
        {
            return status.ToFailureResponseOf<object>(error);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, IReadOnlyList<Error> errors)
        {
            return status.ToFailureResponseOf<object>(errors);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, ValidationFailure failure)
        {
            return status.ToFailureResponseOf<object>(failure);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, IReadOnlyList<ValidationFailure> failures)
        {
            return status.ToFailureResponseOf<object>(failures);
        }

        public static IResponse ToFailureResponse<TEnum>(this HttpStatusCode status, TEnum @enum) where TEnum : struct, Enum
        {
            return status.ToFailureResponseOf<object, TEnum>(@enum);
        }

        public static IResponse ToFailureResponse<TEnum>(this HttpStatusCode status, IEnumerable<TEnum> enums) where TEnum : struct, Enum
        {
            return status.ToFailureResponseOf<object, TEnum>(enums);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exception.ToResponse<object>(status, traceLevel);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, IEnumerable<Exception> exceptions, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exceptions.ToResponse<object>(status, traceLevel);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, string error)
        {
            return status.ToFailureResponseOf<object>(error);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, string title, string description)
        {
            return status.ToFailureResponseOf<object>(title, description);
        }

        public static IResponse ToFailureResponse(this HttpStatusCode status, IEnumerable<string> errors)
        {
            return status.ToFailureResponseOf<object>(errors);
        }
    }
}