using Bunit;
using Xunit;
using Example;
using Example.Components;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public void MovingBetweenStepsRetainsTheModel()
    {
        using var c = new BunitContext();
        var view = c.Render<Home>();
        view.Find("button").Click();
        Assert.Contains("Step 1 of 2", view.Markup);
        view.FindAll("input")[0].Change("Ada");
        view.FindAll("input")[1].Change("ada@example.com");
        view.Find("button").Click();
        Assert.Contains("Step 2 of 2", view.Markup);
        Assert.Contains("ada@example.com", view.Markup);
        view.Find("button").Click();
        Assert.Equal("Ada", view.FindAll("input")[0].GetAttribute("value"));
    }
}
