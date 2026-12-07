using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Ogu.Response.Abstractions;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Ogu.Response
{
    public static class Extensions
    {
        public static Task ExecuteResultAsync(this IActionResult actionResult, HttpContext context)
        {
            return actionResult.ExecuteResultAsync(new ActionContext(context, context.GetRouteData() ?? new RouteData(), new ActionDescriptor()));
        }

        public static IReadOnlyList<ValidationFailure> ToValidationFailures(this ModelStateDictionary modelState)
        {
            return modelState.SelectMany(entry => entry.Value.Errors.Select(error =>
                new ValidationFailure(entry.Key, error.ErrorMessage, entry.Value.AttemptedValue))).ToArray();
        }

        public static Response<NoData> ToResponse(this ModelStateDictionary modelState, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            return modelState.ToResponse<NoData>(status);
        }

        public static Response<T> ToResponse<T>(this ModelStateDictionary modelState, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            return Response.Fail<T>(status, Error.Validation(modelState.ToValidationFailures()));
        }

        public static IResponse ToFailureResponse(this HttpStatusCode statusCode, ModelStateDictionary modelState)
        {
            return modelState.ToResponse<object>(statusCode);
        }

        public static IResponse<TData> ToFailureResponseOf<TData>(this HttpStatusCode statusCode, ModelStateDictionary modelState)
        {
            return modelState.ToResponse<TData>(statusCode);
        }

        public static IResponse<T> ToResponseOf<T>(this ModelStateDictionary modelState)
        {
            return modelState.ToResponse<T>();
        }

        public static IActionResult ToAction(this ModelStateDictionary modelState)
        {
            return modelState.ToResponse().ToAction();
        }

        public static IActionResult ToAction<T>(this ModelStateDictionary modelState)
        {
            return modelState.ToResponse<T>().ToAction();
        }

        public static IActionResult ToAction(this IResponse response)
        {
            var statusCode = (int)response.Status;
            return ResponseDefaults.NoResponseStatusCodes.Contains(statusCode)
                ? (IActionResult)new StatusCodeResult(statusCode)
                : new ObjectResult(response) { StatusCode = statusCode };
        }

        public static IActionResult ToAction<T>(this IResponse<T> response)
        {
            return ((IResponse)response).ToAction();
        }
    }
}