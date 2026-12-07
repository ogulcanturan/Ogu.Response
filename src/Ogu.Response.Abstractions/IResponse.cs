using System.Collections.Generic;
using System.Net;

namespace Ogu.Response.Abstractions
{
    /// <summary>Represents an operation response without specifying the type of its data.</summary>
    public interface IResponse
    {
        /// <summary>Indicates whether the operation was successful.</summary>
        bool Success { get; }

        /// <summary>The HTTP status code associated with the response.</summary>
        HttpStatusCode Status { get; }

        /// <summary>The data returned by the operation, if any.</summary>
        object Data { get; }

        /// <summary>Errors that occurred during the operation.</summary>
        IReadOnlyList<Error> Errors { get; }

        /// <summary>Additional response metadata stored as key-value pairs.</summary>
        IReadOnlyDictionary<string, object> Extras { get; }
    }
}