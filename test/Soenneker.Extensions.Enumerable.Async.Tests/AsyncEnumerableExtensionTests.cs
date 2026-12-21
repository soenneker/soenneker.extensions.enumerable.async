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
}
