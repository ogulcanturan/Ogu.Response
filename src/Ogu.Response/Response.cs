using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;

namespace Ogu.Response
{
    public static class Response
    {
        internal static readonly IReadOnlyDictionary<string, object> EmptyExtras =
            new ReadOnlyDictionary<string, object>(new Dictionary<string, object>());

        public static Response<TData> Ok<TData>(TData data, HttpStatusCode status = HttpStatusCode.OK)
        {
            return Response<TData>.Create(data, true, status);
        }

        public static Response<NoData> Empty(HttpStatusCode status = HttpStatusCode.OK)
        {
            return Ok(default(NoData), status);
        }

        public static Response<NoData> Fail(HttpStatusCode status)
        {
            return Fail<NoData>(status);
        }

        public static Response<NoData> Fail(HttpStatusCode status, Error error)
        {
            return Fail<NoData>(status, error);
        }

        public static Response<NoData> Fail(HttpStatusCode status, IReadOnlyList<Error> errors)
        {
            return Fail<NoData>(status, errors);
        }

        public static Response<TData> Fail<TData>(HttpStatusCode status)
        {
            return Response<TData>.Create(default, false, status);
        }

        public static Response<TData> Fail<TData>(HttpStatusCode status, Error error)
        {
            return Response<TData>.Fail(status, error);
        }

        public static Response<TData> Fail<TData>(HttpStatusCode status, IReadOnlyList<Error> errors)
        {
            return new Response<TData>(default, false, status, errors: errors);
        }
    }

    public readonly struct NoData { }
}