using Microsoft.Extensions.DependencyInjection;
using Bunit;
using Xunit;
using Example.Components;

public class BookingTests
{
    [Fact]
    public void CapacityIsEnforced()
    {
        using var context = new BunitContext();
        var cut = context.Render<BookingCounter>(p => p.Add(x => x.Capacity, 2));
        cut.Find("button").Click();
        cut.Find("button").Click();
        Assert.Contains("2 / 2", cut.Markup);
        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void ParentReceivesCount()
    {
        using var context = new BunitContext();
        var received = 0;
        var cut = context.Render<BookingCounter>(p => p.Add(x => x.Changed, (int value) => received = value));
        cut.Find("button").Click();
        Assert.Equal(1, received);
    }

    [Fact]
    public void EmptyEmailCannotRegister()
    {
        using var context = new BunitContext();
        var cut = context.Render<BookingForm>();
        cut.Find("form").Submit();
        Assert.DoesNotContain("Registered", cut.Find("[role=status]").TextContent);
        Assert.Contains("required", cut.Markup, StringComparison.OrdinalIgnoreCase);
    }
}

public class HttpTests
{
    [Fact]
    public void ComponentRendersUnavailableResponse()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton(new HttpClient(new Unavailable()) { BaseAddress = new Uri("https://example.test/") });
        var cut = context.Render<RemoteProducts>();
        cut.WaitForAssertion(() => Assert.Contains("Catalog unavailable", cut.Markup));
    }

    [Fact]
    public async Task HandlesUnavailableApi()
    {
        using var client = new HttpClient(new Unavailable());
        var response = await client.GetAsync("https://example.test/products");
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    private sealed class Unavailable : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable));
    }
}
