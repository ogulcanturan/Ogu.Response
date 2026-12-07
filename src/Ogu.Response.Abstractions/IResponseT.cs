namespace Ogu.Response.Abstractions
{
    /// <summary>Represents an operation response with a strongly typed payload.</summary>
    /// <typeparam name="TData">The type of data contained in the response.</typeparam>
    public interface IResponse<out TData> : IResponse
    {
        /// <summary>
        /// The data returned by the operation. This may be the default value of <typeparamref name="TData"/> on failure.
        /// </summary>
        new TData Data { get; }
    }
}