using System.Collections.Generic;
using System.Net;
using Ogu.Response.Abstractions;

namespace Ogu.Response
{
    public static class ValidationFailureExtensions
    {
        public static Response<NoData> ToResponse(this ValidationFailure failure)
        {
            return failure.ToResponse<NoData>();
        }

        public static Response<NoData> ToResponse(this IReadOnlyList<ValidationFailure> failures)
        {
            return failures.ToResponse<NoData>();
        }

        public static Response<TData> ToResponse<TData>(this ValidationFailure failure)
        {
            return Response.Fail<TData>(HttpStatusCode.BadRequest, Error.Validation(failure));
        }

        public static Response<TData> ToResponse<TData>(this IReadOnlyList<ValidationFailure> failures)
        {
            return Response.Fail<TData>(HttpStatusCode.BadRequest, Error.Validation(failures));
        }

        public static IResponse<TData> ToResponseOf<TData>(this ValidationFailure failure)
        {
            return failure.ToResponse<TData>();
        }

        public static IResponse<TData> ToResponseOf<TData>(this IReadOnlyList<ValidationFailure> failures)
        {
            return failures.ToResponse<TData>();
        }
    }
}