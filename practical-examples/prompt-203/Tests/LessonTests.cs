using Bunit;
using Xunit;
using Example;
using Example.Components;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public void StablePrimitiveSkipsUnnecessaryParameterDelivery()
    {
        using var c = new BunitContext();
        var view = c.Render<Home>();
        Assert.Contains("parameter deliveries: 1", view.FindAll("article")[0].TextContent);
        view.FindAll("button")[0].Click();
        Assert.Contains("parameter deliveries: 1", view.FindAll("article")[0].TextContent);
        Assert.Contains("Parameter deliveries: 2", view.FindAll("article")[1].TextContent);
        view.FindAll("button")[1].Click();
        Assert.Contains("parameter deliveries: 2", view.FindAll("article")[0].TextContent);
    }
}
