using Bunit;
using Xunit;
using Example;
using Example.Components;
using Microsoft.Extensions.DependencyInjection;

public class LessonTests
{
    [Fact]
    public void CorrectingAFieldClearsItsCustomError()
    {
        using var c = new BunitContext();
        var view = c.Render<Home>();
        view.Find("textarea").Change(new string ('x', 25));
        Assert.Contains("Keep notes at or below 20 characters", view.Markup);
        view.Find("textarea").Change("Short note");
        Assert.DoesNotContain("Keep notes at or below 20 characters", view.Markup);
        view.Find("form").Submit();
        Assert.Contains("Notes accepted", view.Markup);
    }
}
