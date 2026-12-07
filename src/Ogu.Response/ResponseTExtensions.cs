using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Ogu.Response
{
    public static class ResponseTExtensions
    {
        /// <summary>Converts a response to an <see cref="IResponse{TData}"/>.</summary>
        /// <typeparam name="TData">The target type of the response data.</typeparam>
        /// <param name="response">The response to convert.</param>
        /// <returns>A typed response that preserves the original outcome, HTTP status, errors, and extras.</returns>
        /// <remarks>A response without a payload uses the default value of <typeparamref name="TData"/>.</remarks>
        /// <exception cref="InvalidCastException">The payload cannot be converted to <typeparamref name="TData"/>.</exception>
        /// <exception cref="FormatException">The payload has an invalid format for <typeparamref name="TData"/>.</exception>
        public static IResponse<TData> ToResponseOf<TData>(this IResponse response)
        {
            if (response is Response<TData> typedResponse)
            {
                return typedResponse;
            }

            var value = response.Data;
            TData data;
            switch (value)
            {
                case null:
                case NoData _:
                    data = default;
                    break;
                case TData typedData:
                    data = typedData;
                    break;
                default:
                    data = (TData)Convert.ChangeType(value, typeof(TData));
                    break;
            }

            return new Response<TData>(data, response.Success, response.Status, extras: response.Extras, errors: response.Errors);
        }

        /// <summary>Creates a failed response with a default payload and the source status, errors, and metadata.</summary>
        public static Response<TData> ToFailureOf<TData>(this IResponse response)
        {
            return new Response<TData>(default, false, response.Status, extras: response.Extras, errors: response.Errors);
        }

        public static IResponse<TData> ToSuccessResponseOf<TData>(this HttpStatusCode status, TData data)
        {
            return Response.Ok(data, status);
        }

        public static IResponse<TData> ToSuccessResponseOf<TData>(this HttpStatusCode status)
        {
            return status.ToSuccessResponseOf<TData>(default);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status)
        {
            return Response.Fail<TData>(status);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, Error error)
        {
            return Response.Fail<TData>(status, error);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, IReadOnlyList<Error> errors)
        {
            return Response.Fail<TData>(status, errors);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, ValidationFailure failure)
        {
            return status.ToFailureResponseOf<TData>(Error.Validation(failure));
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, IReadOnlyList<ValidationFailure> failures)
        {
            return status.ToFailureResponseOf<TData>(Error.Validation(failures));
        }

        public static IResponse<TData> ToFailureResponseOf<TData, TEnum>(this HttpStatusCode status, TEnum @enum) where TEnum : struct, Enum
        {
            return status.ToFailureResponseOf<TData>(@enum.ToError());
        }

        public static IResponse<TData> ToFailureResponseOf<TData, TEnum>(this HttpStatusCode status, IEnumerable<TEnum> enums) where TEnum : struct, Enum
        {
            return status.ToFailureResponseOf<TData>(enums.Select(value => value.ToError()).ToArray());
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return status.ToFailureResponseOf<TData>(exception.ToError(traceLevel));
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, IEnumerable<Exception> exceptions, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return status.ToFailureResponseOf<TData>(exceptions.Select(exception => exception.ToError(traceLevel)).ToArray());
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, string error)
        {
            return status.ToFailureResponseOf<TData>(Error.Create(error));
        }

        public static IResponse<TData> ToFailureResponse<TData>(this HttpStatusCode status, string title, string description)
        {
            return status.ToFailureResponseOf<TData>(title, description);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, string title, string description)
        {
            return status.ToFailureResponseOf<TData>(new Error(title, description));
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode status, IEnumerable<string> errors)
        {
            return status.ToFailureResponseOf<TData>(errors.Select(Error.Create).ToArray());
        }
    }
}