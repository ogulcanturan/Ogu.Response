using Ogu.Response.Abstractions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;

namespace Ogu.Response
{
    /// <inheritdoc cref="IResponse{TData}"/>
    public sealed class Response<TData> : IResponse<TData>
    {
        private ExtraDictionary _extras;

        public Response(TData data, bool success, HttpStatusCode status, IReadOnlyDictionary<string, object> extras = null,
            IReadOnlyList<Error> errors = null)
            : this(success, status, data, CollectionSnapshot.Copy(errors), SnapshotExtras(extras))
        {
        }

        private Response(bool success, HttpStatusCode status, TData data, IReadOnlyList<Error> errors,
            ExtraDictionary extras)
        {
            Data = data;
            Success = success;
            Status = status;
            Errors = errors;
            _extras = extras;
        }

        /// <inheritdoc cref="IResponse.Success"/>
        public bool Success { get; }

        /// <inheritdoc cref="IResponse.Status"/>
        public HttpStatusCode Status { get; }

        /// <inheritdoc cref="IResponse{TData}.Data"/>
        public TData Data { get; }

        /// <inheritdoc cref="IResponse.Errors"/>
        public IReadOnlyList<Error> Errors { get; }

        /// <summary>A read-only view of the current response metadata.</summary>
        public IReadOnlyDictionary<string, object> Extras => _extras ?? Response.EmptyExtras;

        object IResponse.Data => Data;

        /// <summary>Adds or replaces a metadata entry in place and returns this response.</summary>
        /// <remarks>Set metadata before sharing, caching, or serializing the response.</remarks>
        public Response<TData> SetExtra(string key, object value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            var extras = _extras ?? (_extras = new ExtraDictionary(1));
            extras.Set(key, value);
            return this;
        }

        /// <summary>Merges metadata in place, replacing entries with matching keys.</summary>
        /// <remarks>Set metadata before sharing, caching, or serializing the response.</remarks>
        public Response<TData> SetExtras(IReadOnlyDictionary<string, object> extras)
        {
            if (extras == null || extras.Count == 0 || ReferenceEquals(extras, _extras))
            {
                return this;
            }

            var target = _extras ?? (_extras = new ExtraDictionary(extras.Count));
            target.SetAll(extras);
            return this;
        }

        public Response<TData> WithExtra(string key, object value)
        {
            var extras = new ExtraDictionary(Extras.Count + 1);
            extras.SetAll(Extras);
            extras.Set(key, value);
            return new Response<TData>(Success, Status, Data, Errors, extras);
        }

        internal static Response<TData> Create(TData data, bool success, HttpStatusCode status)
        {
            return new Response<TData>(success, status, data, Array.Empty<Error>(), null);
        }

        internal static Response<TData> Fail(HttpStatusCode status, Error error)
        {
            if (error == null)
            {
                throw new ArgumentNullException(nameof(error));
            }

            return new Response<TData>(false, status, default, CollectionSnapshot.Single(error), null);
        }

        private static ExtraDictionary SnapshotExtras(IReadOnlyDictionary<string, object> extras)
        {
            if (extras == null || extras.Count == 0)
            {
                return null;
            }

            var snapshot = new ExtraDictionary(extras.Count);
            snapshot.SetAll(extras);
            return snapshot;
        }

        private sealed class ExtraDictionary : ReadOnlyDictionary<string, object>
        {
            internal ExtraDictionary(int capacity) : base(new Dictionary<string, object>(capacity, StringComparer.Ordinal))
            {
            }

            internal void Set(string key, object value)
            {
                Dictionary[key] = value;
            }

            internal void SetAll(IReadOnlyDictionary<string, object> extras)
            {
                var dictionary = Dictionary;
                foreach (var entry in extras)
                {
                    dictionary[entry.Key] = entry.Value;
                }
            }
        }
    }
}