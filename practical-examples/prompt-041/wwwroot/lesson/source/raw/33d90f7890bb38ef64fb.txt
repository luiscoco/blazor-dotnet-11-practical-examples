using Bunit;
using Xunit;
using Example;
using Example.Components;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public void OrdinaryEventsDoNotRepeatInitialization()
    {
        using var c = new BunitContext();
        c.SetRendererInfo(new Microsoft.AspNetCore.Components.RendererInfo("Server", true));
        var view = c.Render<Home>();
        view.WaitForAssertion(() => Assert.Contains("Razor, Forms, APIs", view.Markup));
        var before = view.FindAll(".lab-log li").Count;
        view.Find("button").Click();
        Assert.Equal(before, view.FindAll(".lab-log li").Count);
        Assert.Contains("Ordinary event: 1", view.Markup);
    }
}
