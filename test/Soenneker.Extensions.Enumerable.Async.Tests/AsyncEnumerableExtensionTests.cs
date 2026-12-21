using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enumerable.Async.Tests;

public class AsyncEnumerableExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Empty_results_are_independent_lists()
    {
        var source = System.Linq.AsyncEnumerable.Empty<int>();
        var first = await AsyncEnumerableExtension.ToList(source);
        first.Add(1);
        if ((await AsyncEnumerableExtension.ToList(source)).Count != 0)
            throw new System.InvalidOperationException();
    }

    [Test]
    public async System.Threading.Tasks.Task Cancellation_awaits_async_iterator_cleanup()
    {
        bool disposed = false;
        using var source = new System.Threading.CancellationTokenSource();

        async System.Collections.Generic.IAsyncEnumerable<int> Items(
            [System.Runtime.CompilerServices.EnumeratorCancellation] System.Threading.CancellationToken token = default)
        {
            try
            {
                yield return 1;
                source.Cancel();
                token.ThrowIfCancellationRequested();
            }
            finally
            {
                await System.Threading.Tasks.Task.Yield();
                disposed = true;
            }
        }

        try
        {
            await Items().ToList(source.Token);
            throw new System.InvalidOperationException("Expected cancellation.");
        }
        catch (System.OperationCanceledException ex) when (ex.CancellationToken == source.Token)
        {
            if (!disposed)
                throw new System.InvalidOperationException("Cleanup was not awaited.");
        }
    }
}
