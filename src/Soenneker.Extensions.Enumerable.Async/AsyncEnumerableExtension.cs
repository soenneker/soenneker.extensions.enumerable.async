using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Extensions.Enumerable.Async;

/// <summary>
/// A collection of helpful AsyncEnumerable extension methods
/// </summary>
public static class AsyncEnumerableExtension
{
    /// <summary>
    /// Iterates through the async enumerable, awaiting
    /// </summary>
    /// <remarks>Does not maintain synchronization context</remarks>
    /// <returns>Iterates through the async enumerable, awaiting.</returns>
    [Pure]
    public static ValueTask<List<T>> ToList<T>(this IAsyncEnumerable<T> enumerable, CancellationToken cancellationToken = default)
    {
        if (!cancellationToken.IsCancellationRequested && ReferenceEquals(enumerable, System.Linq.AsyncEnumerable.Empty<T>()))
            return new ValueTask<List<T>>(new List<T>());

        return Collect(enumerable, cancellationToken);
    }

    private static async ValueTask<List<T>> Collect<T>(IAsyncEnumerable<T> enumerable, CancellationToken cancellationToken)
    {
        int capacity = enumerable is ICollection<T> c ? c.Count : enumerable is IReadOnlyCollection<T> rc ? rc.Count : 0;

        var result = new List<T>(capacity);

        IAsyncEnumerator<T> iterator = enumerable.GetAsyncEnumerator(cancellationToken);
        try
        {
            while (await iterator.MoveNextAsync().ConfigureAwait(false))
                result.Add(iterator.Current);
        }
        finally
        {
            if (iterator is not null)
                await iterator.DisposeAsync().ConfigureAwait(false);
        }

        return result;
    }
}