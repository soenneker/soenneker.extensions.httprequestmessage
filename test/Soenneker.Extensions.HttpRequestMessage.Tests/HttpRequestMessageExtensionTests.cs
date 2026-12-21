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
}
