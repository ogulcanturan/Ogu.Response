using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Ogu.Response
{
    public static class ExceptionExtensions
    {
        public static Response<NoData> ToResponse(this Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exception.ToResponse<NoData>(traceLevel);
        }

        public static Response<NoData> ToResponse(this IEnumerable<Exception> exceptions, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exceptions.ToResponse<NoData>(traceLevel);
        }

        public static Response<TData> ToResponse<TData>(this Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exception.ToResponse<TData>(HttpStatusCode.InternalServerError, traceLevel);
        }

        public static Response<TData> ToResponse<TData>(this IEnumerable<Exception> exceptions, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return exceptions.ToResponse<TData>(HttpStatusCode.InternalServerError, traceLevel);
        }

        public static IResponse<TData> ToResponseOf<TData>(this Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return HttpStatusCode.InternalServerError.ToFailureResponseOf<TData>(exception, traceLevel);
        }

        public static IResponse<TData> ToResponseOf<TData>(this IEnumerable<Exception> exceptions, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return HttpStatusCode.InternalServerError.ToFailureResponseOf<TData>(exceptions, traceLevel);
        }

        public static Error ToError(this Exception exception, ExceptionTraceLevel traceLevel = ExceptionTraceLevel.Basic)
        {
            return Error.FromException(exception, traceLevel);
        }

        internal static Response<TData> ToResponse<TData>(this Exception exception, HttpStatusCode status, ExceptionTraceLevel traceLevel)
        {
            return exception is AggregateException
                ? Response.Fail<TData>(status, GetErrors(exception, traceLevel).ToArray())
                : Response.Fail<TData>(status, exception.ToError(traceLevel));
        }

        internal static Response<TData> ToResponse<TData>(this IEnumerable<Exception> exceptions, HttpStatusCode status, ExceptionTraceLevel traceLevel)
        {
            var errors = exceptions.SelectMany(exception => GetErrors(exception, traceLevel)).ToArray();
            return Response.Fail<TData>(status, errors);
        }

        private static IEnumerable<Error> GetErrors(Exception exception, ExceptionTraceLevel traceLevel)
        {
            return exception is AggregateException aggregate
                ? aggregate.InnerExceptions.Select(inner => inner.ToError(traceLevel))
                : Enumerable.Repeat(exception.ToError(traceLevel), 1);
        }
    }
}