using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.HttpRequestMessage.Tests;

public class HttpRequestMessageExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Clone_preserves_options_and_headers()
    {
        using var request = new System.Net.Http.HttpRequestMessage();
        var key = new System.Net.Http.HttpRequestOptionsKey<int>("count");
        request.Options.Set(key, 12);
        request.Headers.Add("X-Example", "value");
        using var copy = await request.Clone();
        if (!copy.Options.TryGetValue(key, out int count) || count != 12 || !copy.Headers.Contains("X-Example"))
            throw new System.InvalidOperationException();
    }

    [Test]
    public async System.Threading.Tasks.Task Clone_preserves_single_and_multiple_header_values()
    {
        using var request = new System.Net.Http.HttpRequestMessage();
        request.Headers.TryAddWithoutValidation("X-One", "a,b");
        request.Headers.TryAddWithoutValidation("X-Many", new[] { "x", "y" });
        using var copy = await request.Clone();
        request.Headers.Clear();
        await Assert.That(System.Linq.Enumerable.ToArray(copy.Headers.GetValues("X-One"))).IsEquivalentTo(new[] { "a,b" });
        await Assert.That(System.Linq.Enumerable.ToArray(copy.Headers.GetValues("X-Many"))).IsEquivalentTo(new[] { "x", "y" });
    }
}
