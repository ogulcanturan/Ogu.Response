using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Ogu.Response
{
    internal static class CollectionSnapshot
    {
        internal static IReadOnlyList<T> Copy<T>(IReadOnlyList<T> items)
        {
            if (items is Snapshot<T>)
            {
                return items;
            }

            var count = items?.Count ?? 0;
            if (count == 0)
            {
                return Array.Empty<T>();
            }

            var snapshot = new T[count];
            for (var index = 0; index < count; index++)
            {
                snapshot[index] = items[index];
            }

            return new Snapshot<T>(snapshot);
        }

        internal static IReadOnlyList<T> Single<T>(T item)
        {
            return new Snapshot<T>(new[] { item });
        }

        private sealed class Snapshot<T> : ReadOnlyCollection<T>
        {
            internal Snapshot(T[] items) : base(items) { }
        }
    }
}